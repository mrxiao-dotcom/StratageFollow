namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 延时换汇同步
/// </summary>
public class SyncDelaySwapField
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
    /// 源金额
    /// </summary>
    public double FromAmount { get; set; }
    /// <summary>
    /// 源换汇冻结金额(可用冻结)
    /// </summary>
    public double FromFrozenSwap { get; set; }
    /// <summary>
    /// 源剩余换汇额度(可提冻结)
    /// </summary>
    public double FromRemainSwap { get; set; }
    /// <summary>
    /// 目标币种
    /// </summary>
    public string ToCurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 目标金额
    /// </summary>
    public double ToAmount { get; set; }
    /// <summary>
    /// 是否手工换汇
    /// </summary>
    public int IsManualSwap { get; set; }
    /// <summary>
    /// 是否将所有外币的剩余换汇额度设置为0
    /// </summary>
    public int IsAllRemainSetZero { get; set; }
}
