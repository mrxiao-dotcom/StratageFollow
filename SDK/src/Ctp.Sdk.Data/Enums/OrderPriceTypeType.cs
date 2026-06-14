namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个报单价格条件类型
/// </summary>
public enum OrderPriceTypeType : byte
{
    /// <summary>
    /// 任意价
    /// </summary>
    AnyPrice = (byte)'1',
    /// <summary>
    ///限价
    /// </summary>
    LimitPrice = (byte)'2',
    /// <summary>
    ///最优价
    /// </summary>
    BestPrice = (byte)'3',
    /// <summary>
    ///最新价
    /// </summary>
    LastPrice = (byte)'4',
    /// <summary>
    ///最新价浮动上浮1个ticks
    /// </summary>
    LastPricePlusOneTicks = (byte)'5',
    /// <summary>
    ///最新价浮动上浮2个ticks
    /// </summary>
    LastPricePlusTwoTicks = (byte)'6',
    /// <summary>
    ///最新价浮动上浮3个ticks
    /// </summary>
    LastPricePlusThreeTicks = (byte)'7',
    /// <summary>
    ///卖一价
    /// </summary>
    AskPrice1 = (byte)'8',
    /// <summary>
    ///卖一价浮动上浮1个ticks
    /// </summary>
    AskPrice1PlusOneTicks = (byte)'9',
    /// <summary>
    ///卖一价浮动上浮2个ticks 
    /// </summary>
    AskPrice1PlusTwoTicks = (byte)'A',
    /// <summary>
    ///卖一价浮动上浮3个ticks
    /// </summary>
    AskPrice1PlusThreeTicks = (byte)'B',
    /// <summary>
    ///买一价
    /// </summary>
    BidPrice1 = (byte)'C',
    /// <summary>
    ///买一价浮动上浮1个ticks
    /// </summary>
    BidPrice1PlusOneTicks = (byte)'D',
    /// <summary>
    ///买一价浮动上浮2个ticks
    /// </summary>
    BidPrice1PlusTwoTicks = (byte)'E',
    /// <summary>
    ///买一价浮动上浮3个ticks
    /// </summary>
    BidPrice1PlusThreeTicks = (byte)'F',
    /// <summary>
    ///五档价
    /// </summary>
    FiveLevelPrice = (byte)'G'
}
