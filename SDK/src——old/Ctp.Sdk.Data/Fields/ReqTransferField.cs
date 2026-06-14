using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 转账请求
/// </summary>
public class ReqTransferField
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
    /// 交易ID
    /// </summary>
    public int TId { get; set; }
    /// <summary>
    /// 转账交易状态
    /// </summary>
    public TransferStatusType TransferStatus { get; set; }
    /// <summary>
    /// 长客户姓名
    /// </summary>
    public string LongCustomerName { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public ReqTransferField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="reqTransfer"></param>
    public ReqTransferField(CThostFtdcReqTransferField reqTransfer)
    {
        TradeCode = reqTransfer.TradeCode;
        BankId = reqTransfer.BankId;
        BankBranchId = reqTransfer.BankBranchId;
        BrokerId = reqTransfer.BrokerId;
        BrokerBranchId = reqTransfer.BrokerBranchId;
        TradeDate = reqTransfer.TradeDate;
        TradeTime = reqTransfer.TradeTime;
        BankSerial = reqTransfer.BankSerial;
        TradingDay = reqTransfer.TradingDay;
        PlateSerial = reqTransfer.PlateSerial;
        LastFragment = reqTransfer.LastFragment;
        SessionId = reqTransfer.SessionId;
        CustomerName = reqTransfer.CustomerName;
        IdCardType = reqTransfer.IdCardType;
        IdentifiedCardNo = reqTransfer.IdentifiedCardNo;
        CustType = reqTransfer.CustType;
        BankAccount = reqTransfer.BankAccount;
        BankPassWord = reqTransfer.BankPassWord;
        AccountId = reqTransfer.AccountId;
        Password = reqTransfer.Password;
        InstallId = reqTransfer.InstallId;
        FutureSerial = reqTransfer.FutureSerial;
        UserId = reqTransfer.UserId;
        VerifyCertNoFlag = reqTransfer.VerifyCertNoFlag;
        CurrencyId = reqTransfer.CurrencyId;
        TradeAmount = reqTransfer.TradeAmount;
        FutureFetchAmount = reqTransfer.FutureFetchAmount;
        FeePayFlag = reqTransfer.FeePayFlag;
        CustFee = reqTransfer.CustFee;
        BrokerFee = reqTransfer.BrokerFee;
        Message = reqTransfer.Message;
        Digest = reqTransfer.Digest;
        BankAccType = reqTransfer.BankAccType;
        DeviceId = reqTransfer.DeviceId;
        BankSecuAccType = reqTransfer.BankSecuAccType;
        BrokerIdByBank = reqTransfer.BrokerIdByBank;
        BankSecuAcc = reqTransfer.BankSecuAcc;
        BankPwdFlag = reqTransfer.BankPwdFlag;
        SecuPwdFlag = reqTransfer.SecuPwdFlag;
        OperNo = reqTransfer.OperNo;
        RequestId = reqTransfer.RequestId;
        TId = reqTransfer.TId;
        TransferStatus = reqTransfer.TransferStatus;
        LongCustomerName = reqTransfer.LongCustomerName;
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcReqTransferField GetMapField()
    {
        return new CThostFtdcReqTransferField
        {
            TradeCode = TradeCode,
            BankId = BankId,
            BankBranchId = BankBranchId,
            BrokerId = BrokerId,
            BrokerBranchId = BrokerBranchId,
            TradeDate = TradeDate,
            TradeTime = TradeTime,
            BankSerial = BankSerial,
            TradingDay = TradingDay,
            PlateSerial = PlateSerial,
            LastFragment = LastFragment,
            SessionId = SessionId,
            CustomerName = CustomerName,
            IdCardType = IdCardType,
            IdentifiedCardNo = IdentifiedCardNo,
            CustType = CustType,
            BankAccount = BankAccount,
            BankPassWord = BankPassWord,
            AccountId = AccountId,
            Password = Password,
            InstallId = InstallId,
            FutureSerial = FutureSerial,
            UserId = UserId,
            VerifyCertNoFlag = VerifyCertNoFlag,
            CurrencyId = CurrencyId,
            TradeAmount = TradeAmount,
            FutureFetchAmount = FutureFetchAmount,
            FeePayFlag = FeePayFlag,
            CustFee = CustFee,
            BrokerFee = BrokerFee,
            Message = Message,
            Digest = Digest,
            BankAccType = BankAccType,
            DeviceId = DeviceId,
            BankSecuAccType = BankSecuAccType,
            BrokerIdByBank = BrokerIdByBank,
            BankSecuAcc = BankSecuAcc,
            BankPwdFlag = BankPwdFlag,
            SecuPwdFlag = SecuPwdFlag,
            OperNo = OperNo,
            RequestId = RequestId,
            TId = TId,
            TransferStatus = TransferStatus,
            LongCustomerName = LongCustomerName
        };
    }
}
