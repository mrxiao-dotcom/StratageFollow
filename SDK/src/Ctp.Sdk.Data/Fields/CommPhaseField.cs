namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 通讯阶段
/// </summary>
public class CommPhaseField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 通讯时段编号
    /// </summary>
    public short CommPhaseNo { get; set; }
    /// <summary>
    /// 系统编号
    /// </summary>
    public string SystemId { get; set; } = string.Empty;
}
