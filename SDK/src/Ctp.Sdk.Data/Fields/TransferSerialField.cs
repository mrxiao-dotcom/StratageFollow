using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 银期转账交易流水表
/// </summary>
public class TransferSerialField
{
    /// <summary>
    /// 平台流水号
    /// </summary>
    public int PlateSerial { get; set; }
    /// <summary>
    /// 交易发起方日期
    /// </summary>
    public string TradeDate { get; set; } = string.Empty;
    /// <summary>
    /// 交易日期
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 交易时间
    /// </summary>
    public string TradeTime { get; set; } = string.Empty;
    /// <summary>
    /// 交易代码
    /// </summary>
    public string TradeCode { get; set; } = string.Empty;
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 银行编码
    /// </summary>
    public string BankId { get; set; } = string.Empty;
    /// <summary>
    /// 银行分支机构编码
    /// </summary>
    public string BankBranchId { get; set; } = string.Empty;
    /// <summary>
    /// 银行帐号类型
    /// </summary>
    public BankAccTypeType BankAccType { get; set; }
    /// <summary>
    /// 银行帐号
    /// </summary>
    public string BankAccount { get; set; } = string.Empty;
    /// <summary>
    /// 银行流水号
    /// </summary>
    public string BankSerial { get; set; } = string.Empty;
    /// <summary>
    /// 期货公司编码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 期商分支机构代码
    /// </summary>
    public string BrokerBranchId { get; set; } = string.Empty;
    /// <summary>
    /// 期货公司帐号类型
    /// </summary>
    public FutureAccTypeType FutureAccType { get; set; }
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 期货公司流水号
    /// </summary>
    public int FutureSerial { get; set; }
    /// <summary>
    /// 证件类型
    /// </summary>
    public IdCardTypeType IdCardType { get; set; }
    /// <summary>
    /// 证件号码
    /// </summary>
    public string IdentifiedCardNo { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 交易金额
    /// </summary>
    public double TradeAmount { get; set; }
    /// <summary>
    /// 应收客户费用
    /// </summary>
    public double CustFee { get; set; }
    /// <summary>
    /// 应收期货公司费用
    /// </summary>
    public double BrokerFee { get; set; }
    /// <summary>
    /// 有效标志
    /// </summary>
    public AvailabilityFlagType AvailabilityFlag { get; set; }
    /// <summary>
    /// 操作员
    /// </summary>
    public string OperatorCode { get; set; } = string.Empty;
    /// <summary>
    /// 新银行帐号
    /// </summary>
    public string BankNewAccount { get; set; } = string.Empty;
    /// <summary>
    /// 错误代码
    /// </summary>
    public int ErrorId { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public TransferSerialField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="field"></param>
    public TransferSerialField(CThostFtdcTransferSerialField field)
    {
        PlateSerial = field.PlateSerial;
        TradeDate = field.TradeDate;
        TradingDay = field.TradingDay;
        TradeTime = field.TradeTime;
        TradeCode = field.TradeCode;
        SessionId = field.SessionId;
        BankId = field.BankId;
        BankBranchId = field.BankBranchId;
        BankAccType = field.BankAccType;
        BankAccount = field.BankAccount;
        BankSerial = field.BankSerial;
        BrokerId = field.BrokerId;
        BrokerBranchId = field.BrokerBranchId;
        FutureAccType = field.FutureAccType;
        AccountId = field.AccountId;
        InvestorId = field.InvestorId;
        FutureSerial = field.FutureSerial;
        IdCardType = field.IdCardType;
        IdentifiedCardNo = field.IdentifiedCardNo;
        CurrencyId = field.CurrencyId;
        TradeAmount = field.TradeAmount;
        CustFee = field.CustFee;
        BrokerFee = field.BrokerFee;
        AvailabilityFlag = field.AvailabilityFlag;
        OperatorCode = field.OperatorCode;
        BankNewAccount = field.BankNewAccount;
        ErrorId = field.ErrorId;
        ErrorMsg = field.ErrorMsg.BytesToString();
    }
}
