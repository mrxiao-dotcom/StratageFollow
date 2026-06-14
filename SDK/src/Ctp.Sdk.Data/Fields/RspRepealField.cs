using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 冲正响应
/// </summary>
public class RspRepealField
{
    /// <summary>
    /// 冲正时间间隔
    /// </summary>
    public int RepealTimeInterval { get; set; }
    /// <summary>
    /// 已经冲正次数
    /// </summary>
    public int RepealedTimes { get; set; }
    /// <summary>
    /// 银行冲正标志
    /// </summary>
    public BankRepealFlagType BankRepealFlag { get; set; }
    /// <summary>
    /// 期商冲正标志
    /// </summary>
    public BrokerRepealFlagType BrokerRepealFlag { get; set; }
    /// <summary>
    /// 被冲正平台流水号
    /// </summary>
    public int PlateRepealSerial { get; set; }
    /// <summary>
    /// 被冲正银行流水号
    /// </summary>
    public string BankRepealSerial { get; set; } = string.Empty;
    /// <summary>
    /// 被冲正期货流水号
    /// </summary>
    public int FutureRepealSerial { get; set; }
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
    /// 安装编号
    /// </summary>
    public int InstallId { get; set; }
    /// <summary>
    /// 期货公司流水号
    /// </summary>
    public int FutureSerial { get; set; }
    /// <summary>
    /// 用户标识
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 验证客户证件号码标志
    /// </summary>
    public YesNoIndicatorType VerifyCertNoFlag { get; set; }
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 转帐金额
    /// </summary>
    public double TradeAmount { get; set; }
    /// <summary>
    /// 期货可取金额
    /// </summary>
    public double FutureFetchAmount { get; set; }
    /// <summary>
    /// 费用支付标志
    /// </summary>
    public FeePayFlagType FeePayFlag { get; set; }
    /// <summary>
    /// 应收客户费用
    /// </summary>
    public double CustFee { get; set; }
    /// <summary>
    /// 应收期货公司费用
    /// </summary>
    public double BrokerFee { get; set; }
    /// <summary>
    /// 发送方给接收方的消息
    /// </summary>
    public string Message { get; set; } = string.Empty;
    /// <summary>
    /// 摘要
    /// </summary>
    public string Digest { get; set; } = string.Empty;
    /// <summary>
    /// 银行帐号类型
    /// </summary>
    public BankAccTypeType BankAccType { get; set; }
    /// <summary>
    /// 渠道标志
    /// </summary>
    public string DeviceId { get; set; } = string.Empty;
    /// <summary>
    /// 期货单位帐号类型
    /// </summary>
    public BankAccTypeType BankSecuAccType { get; set; }
    /// <summary>
    /// 期货公司银行编码
    /// </summary>
    public string BrokerIdByBank { get; set; } = string.Empty;
    /// <summary>
    /// 期货单位帐号
    /// </summary>
    public string BankSecuAcc { get; set; } = string.Empty;
    /// <summary>
    /// 银行密码标志
    /// </summary>
    public PwdFlagType BankPwdFlag { get; set; }
    /// <summary>
    /// 期货资金密码核对标志
    /// </summary>
    public PwdFlagType SecuPwdFlag { get; set; }
    /// <summary>
    /// 交易柜员
    /// </summary>
    public string OperNo { get; set; } = string.Empty;
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 交易Id
    /// </summary>
    public int TId { get; set; }
    /// <summary>
    /// 转账交易状态
    /// </summary>
    public TransferStatusType TransferStatus { get; set; }
    /// <summary>
    /// 错误代码
    /// </summary>
    public int ErrorId { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;
    /// <summary>
    /// 长客户姓名
    /// </summary>
    public string LongCustomerName { get; set; } = string.Empty;
}
