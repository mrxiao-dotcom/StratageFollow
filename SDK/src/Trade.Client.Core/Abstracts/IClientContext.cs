using Ctp.Sdk.Data.Fields;
using Trade.Client.Core.Enums;

namespace Trade.Client.Core.Abstracts;
/// <summary>
/// 客户端上下文
/// </summary>
public interface IClientContext
{
    /// <summary>
    /// 登录成功事件
    /// </summary>
    public event Action<RspUserLoginField>? OnLoginSuccess;

    /// <summary>
    /// 登录失败事件
    /// </summary>
    public event Action<RspInfoField>? OnLoginFail;

    /// <summary>
    /// 客户端状态变化事件
    /// 第一个参数是旧状态，第二个参数是新状态
    /// </summary>
    public event Action<TradeClientStatus, TradeClientStatus>? OnTradeClientStatusChanged;

    /// <summary>
    /// 相关的回调事件
    /// </summary>
    public event Action<string, object?, RspInfoField?>? OnCallBack;

    /// <summary>
    /// 客户端状态
    /// </summary>
    public TradeClientStatus TradeClientStatus { get; }

    /// <summary>
    /// 登录失败信息
    /// </summary>
    public RspInfoField LoginFailInfo { get; }

    /// <summary>
    /// 登录成功信息
    /// </summary>
    public RspUserLoginField RspUserLogin { get; }
}
