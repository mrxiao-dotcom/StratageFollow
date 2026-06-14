namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个成交来源类型
/// </summary>
public enum TradeSourceType : byte
{
    /// <summary>
    /// 来自交易所普通回报
    /// </summary>
    NORMAL = (byte)'0',
    /// <summary>
    /// 来自查询
    /// </summary>
    QUERY = (byte)'1'
}
