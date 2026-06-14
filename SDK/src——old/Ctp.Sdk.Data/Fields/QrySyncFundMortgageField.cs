namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询货币质押流水
/// </summary>
public class QrySyncFundMortgageField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 货币质押流水号
    /// </summary>
    public string MortgageSeqNo { get; set; } = string.Empty;
}
