using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询指定流水号的交易结果请求
/// </summary>
public class ReqQueryTradeResultBySerialField
{
    /// <summary>
    /// 业务功能码
    /// </summary>
    public string TradeCode { get; set; } = string.Empty;
    /// <summary>
    /// 银行代码
    /// </summary>
    public string BankId { get; set; } = string.Empty;
    /// <summary>
    /// 银行分支机构代码
    /// </summary>
    public string BankBranchId { get; set; } = string.Empty;
    /// <summary>
    /// 期商代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 期商分支机构代码
    /// </summary>
    public string BrokerBranchId { get; set; } = string.Empty;
    /// <summary>
    /// 交易日期
    /// </summary>
    public string TradeDate { get; set; } = string.Empty;
    /// <summary>
    /// 交易时间
    /// </summary>
    public string TradeTime { get; set; } = string.Empty;
    /// <summary>
    /// 银行流水号
    /// </summary>
    public string BankSerial { get; set; } = string.Empty;
    /// <summary>
    /// 交易系统日期
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 银期平台消息流水号
    /// </summary>
    public int PlateSerial { get; set; }
    /// <summary>
    /// 最后分片标志
    /// </summary>
    public LastFragmentType LastFragment { get; set; }
    /// <summary>
    /// 会话号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 流水号
    /// </summary>
    public int Reference { get; set; }
    /// <summary>
    /// 本流水号发布者的机构类型
    /// </summary>
    public InstitutionTypeType RefrenceIssureType { get; set; }
    /// <summary>
    /// 本流水号发布者机构编码
    /// </summary>
    public string RefrenceIssure { get; set; } = string.Empty;
    /// <summary>
    /// 客户姓名
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;
    /// <summary>
    /// 证件类型
    /// </summary>
    public IdCardTypeType IdCardType { get; set; }
    /// <summary>
    /// 证件号码
    /// </summary>
    public string IdentifiedCardNo { get; set; } = string.Empty;
    /// <summary>
    /// 客户类型
    /// </summary>
    public CustTypeType CustType { get; set; }
    /// <summary>
    /// 银行帐号
    /// </summary>
    public string BankAccount { get; set; } = string.Empty;
    /// <summary>
    /// 银行密码
    /// </summary>
    public string BankPassWord { get; set; } = string.Empty;
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 期货密码
    /// </summary>
    public string Password { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 转帐金额
    /// </summary>
    public double TradeAmount { get; set; }
    /// <summary>
    /// 摘要
    /// </summary>
    public string Digest { get; set; } = string.Empty;
    /// <summary>
    /// 长客户姓名
    /// </summary>
    public string LongCustomerName { get; set; } = string.Empty;
}
