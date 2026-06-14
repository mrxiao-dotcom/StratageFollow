namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 正在同步中的投资者分组
/// </summary>
public class SyncingInvestorGroupField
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
