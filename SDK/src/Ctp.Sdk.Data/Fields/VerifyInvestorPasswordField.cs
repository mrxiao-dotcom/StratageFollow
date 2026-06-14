namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 校验投资者密码
/// </summary>
public class VerifyInvestorPasswordField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
