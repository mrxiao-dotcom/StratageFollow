namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个结算单月报成交汇总方式类型
/// </summary>
public enum MonthBillTradeSumType : byte
{
    /// <summary>
    ///同日同合约
    /// </summary>
    ByInstrument = (byte)'0',
    /// <summary>
    ///同日同合约同价格
    /// </summary>
    ByDayInsPrc = (byte)'1',
    /// <summary>
    ///同合约
    /// </summary>
    ByDayIns = (byte)'2',
}
