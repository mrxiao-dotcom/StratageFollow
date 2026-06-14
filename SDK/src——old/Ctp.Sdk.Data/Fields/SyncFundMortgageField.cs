namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 货币质押同步
/// </summary>
public class SyncFundMortgageField
{
    /// <summary>
    /// 货币质押流水号
    /// </summary>
    public string MortgageSeqNo { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 源币种
    /// </summary>
    public string FromCurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 质押金额
    /// </summary>
    public double MortgageAmount { get; set; }
    /// <summary>
    /// 目标币种
    /// </summary>
    public string ToCurrencyId { get; set; } = string.Empty;
}
