using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询银行交易明细请求响应
/// </summary>
public class TransferQryDetailRspField
{
    /// <summary>
    /// 交易日期
    /// </summary>
    public string TradeDate { get; set; } = string.Empty;
    /// <summary>
    /// 交易时间
    /// </summary>
    public string TradeTime { get; set; } = string.Empty;
    /// <summary>
    /// 交易代码
    /// </summary>
    public string TradeCode { get; set; } = string.Empty;
    /// <summary>
    /// 期货流水号
    /// </summary>
    public int FutureSerial { get; set; }
    /// <summary>
    /// 期货公司代码
    /// </summary>
    public string FutureId { get; set; } = string.Empty;
    /// <summary>
    /// 资金帐号
    /// </summary>
    public string FutureAccount { get; set; } = string.Empty;
    /// <summary>
    /// 银行流水号
    /// </summary>
    public int BankSerial { get; set; }
    /// <summary>
    /// 银行代码
    /// </summary>
    public string BankId { get; set; } = string.Empty;
    /// <summary>
    /// 银行分中心代码
    /// </summary>
    public string BankBrchId { get; set; } = string.Empty;
    /// <summary>
    /// 银行账号
    /// </summary>
    public string BankAccount { get; set; } = string.Empty;
    /// <summary>
    /// 证件号码
    /// </summary>
    public string CertCode { get; set; } = string.Empty;
    /// <summary>
    /// 货币代码
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;
    /// <summary>
    /// 发生金额
    /// </summary>
    public double TxAmount { get; set; }
    /// <summary>
    /// 有效标志
    /// </summary>
    public TransferValidFlagType Flag { get; set; }
}
