namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个经纪公司类型类型
/// </summary>
public enum BrokerTypeType : byte
{
    /// <summary>
    ///交易会员
    /// </summary>
    Trade = (byte)'0',
    /// <summary>
    ///交易结算会员
    /// </summary>
    TradeSettle = (byte)'1',
}
