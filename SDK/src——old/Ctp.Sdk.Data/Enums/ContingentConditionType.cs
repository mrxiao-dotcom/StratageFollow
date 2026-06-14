namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个触发条件类型
/// </summary>
public enum ContingentConditionType : byte
{
    /// <summary>
    ///立即
    /// </summary>
    Immediately = (byte)'1',
    /// <summary>
    ///止损
    /// </summary>
    Touch = (byte)'2',
    /// <summary>
    ///止赢
    /// </summary>
    TouchProfit = (byte)'3',
    /// <summary>
    ///预埋单
    /// </summary>
    ParkedOrder = (byte)'4',
    /// <summary>
    ///最新价大于条件价
    /// </summary>
    LastPriceGreaterThanStopPrice = (byte)'5',
    /// <summary>
    ///最新价大于等于条件价
    /// </summary>
    LastPriceGreaterEqualStopPrice = (byte)'6',
    /// <summary>
    ///最新价小于条件价
    /// </summary>
    LastPriceLesserThanStopPrice = (byte)'7',
    /// <summary>
    ///最新价小于等于条件价
    /// </summary>
    LastPriceLesserEqualStopPrice = (byte)'8',
    /// <summary>
    ///卖一价大于条件价
    /// </summary>
    AskPriceGreaterThanStopPrice = (byte)'9',
    /// <summary>
    ///卖一价大于等于条件价
    /// </summary>
    AskPriceGreaterEqualStopPrice = (byte)'A',
    /// <summary>
    ///卖一价小于条件价
    /// </summary>
    AskPriceLesserThanStopPrice = (byte)'B',
    /// <summary>
    ///卖一价小于等于条件价
    /// </summary>
    AskPriceLesserEqualStopPrice = (byte)'C',
    /// <summary>
    ///买一价大于条件价
    /// </summary>
    BidPriceGreaterThanStopPrice = (byte)'D',
    /// <summary>
    ///买一价大于等于条件价
    /// </summary>
    BidPriceGreaterEqualStopPrice = (byte)'E',
    /// <summary>
    ///买一价小于条件价
    /// </summary>
    BidPriceLesserThanStopPrice = (byte)'F',
    /// <summary>
    ///买一价小于等于条件价
    /// </summary>
    BidPriceLesserEqualStopPrice = (byte)'H'
}
