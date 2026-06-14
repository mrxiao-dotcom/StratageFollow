namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询错误执行宣告
/// </summary>
public class QryErrExecOrderField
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
