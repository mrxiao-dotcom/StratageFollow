namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个报单类型类型
/// </summary>
public enum OrderTypeType : byte
{
    /// <summary>
    /// 正常
    /// </summary>
    Normal = (byte)'0',
    /// <summary>
    /// 报价衍生
    /// </summary>
    DeriveFromQuote = (byte)'1',
    /// <summary>
    /// 组合衍生
    /// </summary>
    DeriveFromCombination = (byte)'2',
    /// <summary>
    /// 组合报单
    /// </summary>
    Combination = (byte)'3',
    /// <summary>
    /// 条件单
    /// </summary>
    ConditionalOrder = (byte)'4',
    /// <summary>
    /// 互换单
    /// </summary>
    Swap = (byte)'5',
    /// <summary>
    /// 大宗交易成交衍生
    /// </summary>
    DeriveFromBlockTrade = (byte)'6',
    /// <summary>
    /// 期转现成交衍生
    /// </summary>
    DeriveFromEFPTrade = (byte)'7',
}
