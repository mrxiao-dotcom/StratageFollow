namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询组合合约分腿
/// </summary>
public class QryCombinationLegField
{
    /// <summary>
    /// 组合合约代码
    /// </summary>
    public string CombInstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 单腿编号
    /// </summary>
    public int LegId { get; set; }
    /// <summary>
    /// 单腿合约代码
    /// </summary>
    public string LegInstrumentId { get; set; } = string.Empty;
}
