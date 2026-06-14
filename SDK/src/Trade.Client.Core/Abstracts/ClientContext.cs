using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Trade;
using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;
using Trade.Client.Core.Enums;
using Trade.Client.Core.Settings;

namespace Trade.Client.Core.Abstracts;
internal class ClientContext(ITradeApi tradeApi,
                             ClientSetting clientSetting,
                             ILogger<TradeClient> logger,
                             TradeQuery tradeQuery) : IClientContext
{
    public ClientSetting ClientSetting { get; } = clientSetting;

    public TradeQuery TradeQuery { get; } = tradeQuery;

    public ILogger<TradeClient> Logger { get; } = logger;

    public ITradeApi TradeApi { get; } = tradeApi;

    public event Action<RspUserLoginField>? OnLoginSuccess;
    public event Action<RspInfoField>? OnLoginFail;
    public event Action<TradeClientStatus, TradeClientStatus>? OnTradeClientStatusChanged;
    public event Action<string, object?, RspInfoField?>? OnCallBack;

    public TradeClientStatus TradeClientStatus { get; private set; }

    public RspInfoField LoginFailInfo { get; private set; } = new();

    public RspUserLoginField RspUserLogin { get; private set; } = new();

    public void HandleLoginSuccess(RspUserLoginField rspUserLogin)
    {
        RspUserLogin = rspUserLogin;
        OnLoginSuccess?.Invoke(rspUserLogin);
    }

    public void HandleLoginFail(RspInfoField rspInfo)
    {
        LoginFailInfo = rspInfo;
        OnLoginFail?.Invoke(rspInfo);
    }

    public void HandleClientStatusChanged(TradeClientStatus status)
    {
        LogInformation("客户端状态变化{TradeClientStatus}->{status}", TradeClientStatus, status);
        var oldStatus = TradeClientStatus;
        TradeClientStatus = status;
        OnTradeClientStatusChanged?.Invoke(oldStatus, status);
    }

    public void HandleCallBack(object? data, [CallerMemberName] string memberName = "")
    {
        OnCallBack?.Invoke(memberName, data, null);
    }

    public void HandleCallBack(object? data, RspInfoField? rspInfo, [CallerMemberName] string memberName = "")
    {
        OnCallBack?.Invoke(memberName, data, rspInfo);
    }


    public void LogInformation(string? message, params object?[] args)
    {
        Logger.Log(LogLevel.Information, $"[{ClientSetting.UserId}]{message}", args);
    }

    public void DebugInformation(string? message, params object?[] args)
    {
        Logger.Log(LogLevel.Debug, $"[{ClientSetting.UserId}]{message}", args);
    }

    public int GetRequestId()
    {
        return 0;
    }
}
