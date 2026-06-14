namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询出入金流水
/// </summary>
public class QrySyncDepositField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 出入金流水号
    /// </summary>
    public string DepositSeqNo { get; set; } = string.Empty;
}
