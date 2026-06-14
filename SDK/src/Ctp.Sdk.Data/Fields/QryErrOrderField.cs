namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询错误报单
/// </summary>
public class QryErrOrderField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
}
