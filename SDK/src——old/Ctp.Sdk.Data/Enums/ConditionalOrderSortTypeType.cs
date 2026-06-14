namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个条件单索引条件类型
/// </summary>
public enum ConditionalOrderSortTypeType : byte
{
    /// <summary>
    ///使用最新价升序
    /// </summary>
    LastPriceAsc = (byte)'0',
    /// <summary>
    ///使用最新价降序
    /// </summary>
    LastPriceDesc = (byte)'1',
    /// <summary>
    ///使用卖价升序
    /// </summary>
    AskPriceAsc = (byte)'2',
    /// <summary>
    ///使用卖价降序
    /// </summary>
    AskPriceDesc = (byte)'3',
    /// <summary>
    ///使用买价升序
    /// </summary>
    BidPriceAsc = (byte)'4',
    /// <summary>
    ///使用买价降序
    /// </summary>
    BidPriceDesc = (byte)'5',
}
