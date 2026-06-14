namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询经纪公司会员代码
/// </summary>
public class QryPartBrokerField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 会员代码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
}
