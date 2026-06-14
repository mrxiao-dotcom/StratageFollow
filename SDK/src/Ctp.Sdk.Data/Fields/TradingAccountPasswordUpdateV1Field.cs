namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 资金账户口令变更域
/// </summary>
public class TradingAccountPasswordUpdateV1Field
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
    /// 原来的口令
    /// </summary>
    public string OldPassword { get; set; } = string.Empty;
    /// <summary>
    /// 新的口令
    /// </summary>
    public string NewPassword { get; set; } = string.Empty;
}
