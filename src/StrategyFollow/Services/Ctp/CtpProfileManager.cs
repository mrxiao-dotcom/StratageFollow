using Microsoft.Extensions.Logging;
using StrategyFollow.Models;
using Trade.Client.Core;
using Trade.Client.Core.Settings;

namespace StrategyFollow.Services.Ctp;

/// <summary>
/// CTP 连接配置管理器 - 支持多组配置切换
/// </summary>
public class CtpProfileManager
{
    private readonly ILogger<CtpProfileManager> _logger;
    private readonly ILoggerFactory _loggerFactory;
    private readonly Services.Config.CtpProfileService _profileService;

    private CtpService? _currentService;
    private CtpProfile? _currentProfile;
    private TradeClient? _tradeClient;

    public event EventHandler<ConnectionStatus>? OnConnectionStatusChanged;
    public event EventHandler<MarketDataEventArgs>? OnMarketDataReceived;

    public CtpProfile? CurrentProfile => _currentProfile;
    public ConnectionStatus CurrentStatus => new()
    {
        IsTradeConnected = _currentService?.IsTradeConnected ?? false,
        IsMarketConnected = _currentService?.IsMarketConnected ?? false,
        LastConnectedAt = _currentService?.IsMarketConnected == true ? DateTime.Now : null
    };

    public CtpProfileManager(
        ILogger<CtpProfileManager> logger,
        ILoggerFactory loggerFactory,
        Services.Config.CtpProfileService profileService)
    {
        _logger = logger;
        _loggerFactory = loggerFactory;
        _profileService = profileService;
    }

    /// <summary>
    /// 加载并连接默认配置
    /// </summary>
    public async Task ConnectDefaultAsync()
    {
        var profile = await _profileService.GetOrCreateDefaultProfileAsync();
        await ConnectAsync(profile);
    }

    /// <summary>
    /// 连接指定配置
    /// </summary>
    public async Task ConnectAsync(CtpProfile profile)
    {
        // 如果已连接，先断开
        if (_currentService != null)
        {
            await DisconnectAsync();
        }

        _logger.LogInformation("正在切换到配置组: {Name}", profile.Name);
        _currentProfile = profile;

        // 创建新的 CtpService
        _currentService = new CtpService(
            _loggerFactory.CreateLogger<CtpService>(),
            _loggerFactory,
            null!);

        // 订阅事件
        _currentService.OnConnectionStatusChanged += (_, status) =>
        {
            OnConnectionStatusChanged?.Invoke(this, CurrentStatus);
        };
        _currentService.OnMarketDataReceived += (_, args) =>
        {
            OnMarketDataReceived?.Invoke(this, args);
        };
        _currentService.OnError += (_, error) =>
        {
            _logger.LogWarning("CTP错误: {Error}", error);
        };

        // 转换为 CtpConfig
        var config = new CtpConfig
        {
            BrokerId = profile.BrokerId,
            UserId = profile.UserId,
            Password = profile.Password,
            AppId = profile.AppId,
            AuthCode = profile.AuthCode,
            UserProductInfo = profile.UserProductInfo,
            TradeAddress = profile.TradeAddress,
            MdAddress = profile.MdAddress
        };

        // 并行连接交易和行情
        var tradeTask = _currentService.ConnectTradeAsync(config);
        var marketTask = _currentService.ConnectMarketAsync(config);

        await Task.WhenAll(tradeTask, marketTask);

        var tradeResult = await tradeTask;
        var marketResult = await marketTask;

        _logger.LogInformation("配置组 {Name} 连接完成 - 交易: {Trade}, 行情: {Market}",
            profile.Name, tradeResult ? "成功" : "失败", marketResult ? "成功" : "失败");

        OnConnectionStatusChanged?.Invoke(this, CurrentStatus);
    }

    /// <summary>
    /// 断开当前连接
    /// </summary>
    public async Task DisconnectAsync()
    {
        if (_currentService != null)
        {
            _currentService.Disconnect();
            _currentService = null;
        }

        if (_tradeClient != null)
        {
            _tradeClient.Stop();
            _tradeClient = null;
        }

        _currentProfile = null;
        _logger.LogInformation("已断开CTP连接");
        OnConnectionStatusChanged?.Invoke(this, CurrentStatus);
    }

    /// <summary>
    /// 订阅行情
    /// </summary>
    public void Subscribe(IEnumerable<string> instrumentIds)
    {
        _currentService?.Subscribe(instrumentIds);
    }

    /// <summary>
    /// 退订行情
    /// </summary>
    public void Unsubscribe(IEnumerable<string> instrumentIds)
    {
        _currentService?.Unsubscribe(instrumentIds);
    }

    /// <summary>
    /// 发送订单
    /// </summary>
    public Task<string> SendOrderAsync(OrderRequest request)
    {
        return _currentService?.SendOrderAsync(request)
            ?? Task.FromResult(string.Empty);
    }

    /// <summary>
    /// 撤单
    /// </summary>
    public Task<bool> CancelOrderAsync(string orderRef, string instrumentId)
    {
        return _currentService?.CancelOrderAsync(orderRef, instrumentId)
            ?? Task.FromResult(false);
    }
}
