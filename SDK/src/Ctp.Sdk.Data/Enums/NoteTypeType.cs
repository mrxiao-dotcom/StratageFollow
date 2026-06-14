namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个通知类型类型
/// </summary>
public enum NoteTypeType : byte
{
    /// <summary>
    ///交易结算单
    /// </summary>
    TradeSettleBill = (byte)'1',
    /// <summary>
    ///交易结算月报
    /// </summary>
    TradeSettleMonth = (byte)'2',
    /// <summary>
    ///追加保证金通知书
    /// </summary>
    CallMarginNotes = (byte)'3',
    /// <summary>
    ///强行平仓通知书
    /// </summary>
    ForceCloseNotes = (byte)'4',
    /// <summary>
    ///成交通知书
    /// </summary>
    TradeNotes = (byte)'5',
    /// <summary>
    ///交割通知书
    /// </summary>
    DelivNotes = (byte)'6',
}
