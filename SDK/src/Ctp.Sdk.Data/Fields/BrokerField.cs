namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 经纪公司
/// </summary>
public class BrokerField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司简称
    /// </summary>
    public string BrokerAbbr { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司名称
    /// </summary>
    public string BrokerName { get; set; } = string.Empty;
    /// <summary>
    /// 是否活跃
    /// </summary>
    public int IsActive { get; set; }
}
