namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 会员编码和经纪公司编码对照表
/// </summary>
public class PartBrokerField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 会员代码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 是否活跃
    /// </summary>
    public int IsActive { get; set; }
}
