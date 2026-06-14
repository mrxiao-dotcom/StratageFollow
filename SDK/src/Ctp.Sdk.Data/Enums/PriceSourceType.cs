namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个成交价来源类型
/// </summary>
public enum PriceSourceType : byte
{
    /// <summary>
    /// 前成交价
    /// </summary>
    LastPrice = (byte)'0',
    /// <summary>
    /// 买委托价
    /// </summary>
    Buy = (byte)'1',
    /// <summary>
    /// 卖委托价
    /// </summary>
    Sell = (byte)'2',
    /// <summary>
    /// 场外成交价
    /// </summary>
    OTC = (byte)'3'
}
