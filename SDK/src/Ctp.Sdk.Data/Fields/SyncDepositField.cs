namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 出入金同步
/// </summary>
public class SyncDepositField
{
    /// <summary>
    /// 出入金流水号
    /// </summary>
    public string DepositSeqNo { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 入金金额
    /// </summary>
    public double Deposit { get; set; }
    /// <summary>
    /// 是否强制进行
    /// </summary>
    public int IsForce { get; set; }
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
}
