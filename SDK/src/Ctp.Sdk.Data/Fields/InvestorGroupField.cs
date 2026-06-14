namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者组
/// </summary>
public class InvestorGroupField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者分组代码
    /// </summary>
    public string InvestorGroupId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者分组名称
    /// </summary>
    public string InvestorGroupName { get; set; } = string.Empty;
}
