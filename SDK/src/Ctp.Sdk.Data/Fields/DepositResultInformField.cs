namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 验证期货资金密码和客户信息
/// </summary>
public class DepositResultInformField
{
    /// <summary>
    /// 出入金流水号，该流水号为银期报盘返回的流水号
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
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 返回代码
    /// </summary>
    public string ReturnCode { get; set; } = string.Empty;
    /// <summary>
    /// 返回码描述
    /// </summary>
    public string DescrInfoForReturnCode { get; set; } = string.Empty;
}
