namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 换汇可提冻结
/// </summary>
public class SyncDelaySwapFrozenField
{
    /// <summary>
    /// 换汇流水号
    /// </summary>
    public string DelaySwapSeqNo { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 源币种
    /// </summary>
    public string FromCurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 源剩余换汇额度(可提冻结)
    /// </summary>
    public double FromRemainSwap { get; set; }
    /// <summary>
    /// 是否手工换汇
    /// </summary>
    public int IsManualSwap { get; set; }
}
