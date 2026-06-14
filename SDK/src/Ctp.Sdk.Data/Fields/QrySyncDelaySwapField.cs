namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询延时换汇同步
/// </summary>
public class QrySyncDelaySwapField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 延时换汇流水号
    /// </summary>
    public string DelaySwapSeqNo { get; set; } = string.Empty;
}
