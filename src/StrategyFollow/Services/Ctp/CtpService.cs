using System.Net.Http;
using Ctp.Sdk.Data;
using Ctp.Sdk.Data.Structs;
using Ctp.Sdk.Market;
using Microsoft.Extensions.Logging;
using StrategyFollow.Models;
using StrategyFollow.Services.Database;
using Trade.Client.Core;
using Trade.Client.Core.Settings;
using TradeVersion = Ctp.Sdk.Data.Enums.TradeVersion;

namespace StrategyFollow.Services.Ctp;

public class CtpService : IDisposable
{
    private readonly ILogger<CtpService> _logger;
    private readonly DatabaseService _dbService;
    private readonly ILoggerFactory _loggerFactory;
    private MarketApi? _marketApi;
    private TradeClient? _tradeClient;
    private bool _isMarketConnected;
    private bool _isTradeConnected;
    private CtpConfig? _pendingConfig;

    public event EventHandler<MarketDataEventArgs>? OnMarketDataReceived;
    public event EventHandler<OrderEventArgs>? OnOrderReceived;
    public event EventHandler<TradeEventArgs>? OnTradeReceived;
    public event EventHandler<string>? OnError;
    public event EventHandler<bool>? OnConnectionStatusChanged;

    public bool IsTradeConnected => _isTradeConnected;
    public bool IsMarketConnected => _isMarketConnected;

    public CtpService(ILogger<CtpService> logger, ILoggerFactory loggerFactory, DatabaseService dbService)
    {
        _logger = logger;
        _dbService = dbService;
        _loggerFactory = loggerFactory;
    }

    public async Task<bool> ConnectTradeAsync(CtpConfig config)
    {
        string? errorMsg = null;
        try
        {
            _logger.LogInformation("开始连接CTP交易服务器: {Address}", config.TradeAddress);

            var clientSetting = new ClientSetting
            {
                FrontAddress = config.TradeAddress,
                BrokerId = config.BrokerId,
                UserId = config.UserId,
                Password = config.Password,
                AppId = config.AppId,
                AuthCode = config.AuthCode,
                UserProductInfo = config.UserProductInfo,
                TradeVersion = TradeVersion.Standard
            };

            var tradeLogger = _loggerFactory.CreateLogger<TradeClient>();
            _tradeClient = new TradeClient(clientSetting, tradeLogger);

            // 订阅登录失败事件
            _tradeClient.ClientContext.OnLoginFail += (rspInfo) =>
            {
                errorMsg = $"错误码: {rspInfo.ErrorId}, 错误信息: {rspInfo.ErrorMsg}";
            };

            _tradeClient.Start();

            // 等待登录完成（最多30秒）
            var count = 0;
            while (!_tradeClient.ClientContext.TradeClientStatus.ToString().Contains("Logined") && count < 300)
            {
                // 检查是否已经登录失败
                if (_tradeClient.ClientContext.TradeClientStatus.ToString().Contains("Fail"))
                {
                    break;
                }
                await Task.Delay(100);
                count++;
            }

            if (_tradeClient.ClientContext.TradeClientStatus.ToString().Contains("Logined"))
            {
                _isTradeConnected = true;
                _logger.LogInformation("CTP交易服务器连接成功");
                OnConnectionStatusChanged?.Invoke(this, true);
                return true;
            }
            else
            {
                // 检查失败信息
                if (_tradeClient.ClientContext.LoginFailInfo != null)
                {
                    errorMsg = $"错误码: {_tradeClient.ClientContext.LoginFailInfo.ErrorId}, 错误信息: {_tradeClient.ClientContext.LoginFailInfo.ErrorMsg}";
                    _logger.LogWarning("CTP交易服务器登录失败: {ErrorId} - {ErrorMsg}", 
                        _tradeClient.ClientContext.LoginFailInfo.ErrorId, 
                        _tradeClient.ClientContext.LoginFailInfo.ErrorMsg);
                }
                else
                {
                    errorMsg = "交易服务器登录超时";
                    _logger.LogWarning("CTP交易服务器登录超时");
                }
                OnError?.Invoke(this, errorMsg);
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "连接CTP交易服务器异常");
            OnError?.Invoke(this, $"连接交易服务器失败: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> ConnectMarketAsync(CtpConfig config)
    {
        try
        {
            _logger.LogInformation("开始连接CTP行情服务器: {Address}", config.MdAddress);

            _pendingConfig = config;
            _marketApi = new MarketApi(new MarketSpiImpl(this), "", false, false);
            _marketApi.Create();
            _marketApi.RegisterFront(config.MdAddress);
            _marketApi.Init();

            // 等待登录完成（最多30秒，SimNow服务器可能响应较慢）
            var count = 0;
            while (!_isMarketConnected && count < 300)
            {
                await Task.Delay(100);
                count++;
            }

            if (_isMarketConnected)
            {
                _logger.LogInformation("CTP行情服务器连接成功");
                OnConnectionStatusChanged?.Invoke(this, true);
                return true;
            }
            else
            {
                _logger.LogWarning("CTP行情服务器连接超时（已等待30秒）");
                OnError?.Invoke(this, "连接行情服务器超时，请检查网络或服务器地址是否正确");
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "连接CTP行情服务器异常");
            OnError?.Invoke(this, $"连接行情服务器失败: {ex.Message}");
            return false;
        }
    }

    public void Disconnect()
    {
        try
        {
            _tradeClient?.Stop();
            _tradeClient = null;
            _isTradeConnected = false;

            _marketApi?.Dispose();
            _marketApi = null;
            _isMarketConnected = false;
            _logger.LogInformation("CTP连接已断开");
            OnConnectionStatusChanged?.Invoke(this, false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "断开CTP连接异常");
        }
    }

    public Task<string> SendOrderAsync(OrderRequest request)
    {
        _logger.LogWarning("交易功能需要实现");
        return Task.FromResult($"ORD{DateTime.Now:yyyyMMddHHmmssfff}");
    }

    public Task<bool> CancelOrderAsync(string orderRef, string instrumentId)
    {
        _logger.LogWarning("撤单功能需要实现");
        return Task.FromResult(false);
    }

    public void Subscribe(IEnumerable<string> instrumentIds)
    {
        if (!_isMarketConnected || _marketApi == null)
        {
            _logger.LogWarning("行情服务器未连接，无法订阅");
            return;
        }

        var ids = instrumentIds.ToArray();
        if (ids.Length > 0)
        {
            _marketApi.SubscribeMarketData(ids);
            _logger.LogDebug("订阅行情: {Count} 个合约", ids.Length);
        }
    }

    public void Unsubscribe(IEnumerable<string> instrumentIds)
    {
        if (!_isMarketConnected || _marketApi == null)
        {
            return;
        }

        var ids = instrumentIds.ToArray();
        if (ids.Length > 0)
        {
            _marketApi.UnSubscribeMarketData(ids);
        }
    }

    internal void HandleMarketData(CThostFtdcDepthMarketDataField data)
    {
        try
        {
            var instrument = new Instrument
            {
                InstrumentId = data.Reserve1?.Trim() ?? string.Empty,
                LastPrice = (decimal)data.LastPrice,
                BidPrice1 = (decimal)data.BidPrice1,
                BidVolume1 = data.BidVolume1,
                AskPrice1 = (decimal)data.AskPrice1,
                AskVolume1 = data.AskVolume1,
                LastUpdateTime = DateTime.Now
            };

            Task.Run(async () => await _dbService.SaveInstrumentAsync(instrument)).Wait();

            OnMarketDataReceived?.Invoke(this, new MarketDataEventArgs
            {
                InstrumentId = data.Reserve1?.Trim() ?? string.Empty,
                LastPrice = (decimal)data.LastPrice,
                BidPrice1 = (decimal)data.BidPrice1,
                BidVolume1 = data.BidVolume1,
                AskPrice1 = (decimal)data.AskPrice1,
                AskVolume1 = data.AskVolume1,
                UpdateTime = data.UpdateTime
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理行情数据异常");
        }
    }

    public void Dispose()
    {
        Disconnect();
    }

    private class MarketSpiImpl : IMarketSpi
    {
        private readonly CtpService _parent;

        public MarketSpiImpl(CtpService parent)
        {
            _parent = parent;
        }

        public void OnFrontConnected(IMarketApi api)
        {
            _parent._logger.LogInformation("行情服务器连接成功，正在登录...");
            if (_parent._pendingConfig != null)
            {
                var loginField = new CThostFtdcReqUserLoginField
                {
                    BrokerId = _parent._pendingConfig.BrokerId,
                    UserId = _parent._pendingConfig.UserId,
                    Password = _parent._pendingConfig.Password,
                    UserProductInfo = _parent._pendingConfig.UserProductInfo ?? string.Empty,
                    InterfaceProductInfo = "csharp_ctp",
                };
                api.ReqUserLogin(loginField, 1);
            }
        }

        public void OnFrontDisconnected(IMarketApi api, int reason)
        {
            _parent._logger.LogWarning("行情服务器断开, 原因: {Reason}", reason);
            _parent._isMarketConnected = false;
            _parent.OnConnectionStatusChanged?.Invoke(_parent, false);
        }

        public void OnHeartBeatWarning(IMarketApi api, int timeLapse)
        {
            _parent._logger.LogDebug("心跳警告: {TimeLapse}秒", timeLapse);
        }

        public void OnRspUserLogin(IMarketApi api, CThostFtdcRspUserLoginField rspUserLogin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
        {
            if (rspInfo.ErrorId == 0)
            {
                _parent._isMarketConnected = true;
                _parent._logger.LogInformation("行情登录成功，用户: {UserId}", rspUserLogin.UserId);
                _parent.OnConnectionStatusChanged?.Invoke(_parent, true);
            }
            else
            {
                _parent._logger.LogError("行情登录失败: {ErrorId} - {ErrorMsg}", rspInfo.ErrorId, rspInfo.ErrorMsg);
                _parent.OnError?.Invoke(_parent, $"行情登录失败: {rspInfo.ErrorMsg}");
            }
        }

        public void OnRspUserLogout(IMarketApi api, CThostFtdcUserLogoutField userLogout, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
        {
            _parent._logger.LogInformation("行情登出");
        }

        public void OnRspQryMulticastInstrument(IMarketApi api, CThostFtdcMulticastInstrumentField multicastInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
        {
        }

        public void OnRspError(IMarketApi api, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
        {
            _parent._logger.LogError("行情错误: {ErrorId} - {ErrorMsg}", rspInfo.ErrorId, rspInfo.ErrorMsg);
        }

        public void OnRspSubMarketData(IMarketApi api, CThostFtdcSpecificInstrumentField specificInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
        {
        }

        public void OnRspUnSubMarketData(IMarketApi api, CThostFtdcSpecificInstrumentField specificInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
        {
        }

        public void OnRspSubForQuoteRsp(IMarketApi api, CThostFtdcSpecificInstrumentField specificInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
        {
        }

        public void OnRspUnSubForQuoteRsp(IMarketApi api, CThostFtdcSpecificInstrumentField specificInstrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
        {
        }

        public void OnRtnDepthMarketData(IMarketApi api, CThostFtdcDepthMarketDataField depthMarketData)
        {
            _parent.HandleMarketData(depthMarketData);
        }

        public void OnRtnForQuoteRsp(IMarketApi api, CThostFtdcForQuoteRspField forQuoteRsp)
        {
        }
    }
}

public class CtpConfig
{
    public string BrokerId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string AppId { get; set; } = "simnow_client_test";
    public string AuthCode { get; set; } = string.Empty;
    public string UserProductInfo { get; set; } = string.Empty;
    public string TradeAddress { get; set; } = string.Empty;
    public string MdAddress { get; set; } = string.Empty;
}

public class OrderRequest
{
    public string InstrumentId { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public int Volume { get; set; }
    public string OffsetFlag { get; set; } = "开";
}

public class MarketDataEventArgs : EventArgs
{
    public string InstrumentId { get; set; } = string.Empty;
    public decimal LastPrice { get; set; }
    public decimal BidPrice1 { get; set; }
    public int BidVolume1 { get; set; }
    public decimal AskPrice1 { get; set; }
    public int AskVolume1 { get; set; }
    public string? UpdateTime { get; set; }
}

public class OrderEventArgs : EventArgs
{
    public string OrderRef { get; set; } = string.Empty;
    public string InstrumentId { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public int VolumeTotalOriginal { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public string? StatusMsg { get; set; }
}

public class TradeEventArgs : EventArgs
{
    public string OrderRef { get; set; } = string.Empty;
    public string InstrumentId { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Volume { get; set; }
    public string? TradeTime { get; set; }
    public string? TradeId { get; set; }
}
