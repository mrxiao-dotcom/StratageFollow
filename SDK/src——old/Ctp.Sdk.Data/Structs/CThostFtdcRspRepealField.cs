using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///冲正响应
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRspRepealField
{
    ///<summary>
    ///冲正时间间隔
    ///</summary>
    public int RepealTimeInterval;
    ///<summary>
    ///已经冲正次数
    ///</summary>
    public int RepealedTimes;
    ///<summary>
    ///银行冲正标志
    ///</summary>
    public BankRepealFlagType BankRepealFlag;
    ///<summary>
    ///期商冲正标志
    ///</summary>
    public BrokerRepealFlagType BrokerRepealFlag;
    ///<summary>
    ///被冲正平台流水号
    ///</summary>
    public int PlateRepealSerial;
    ///<summary>
    ///被冲正银行流水号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string BankRepealSerial;
    ///<summary>
    ///被冲正期货流水号
    ///</summary>
    public int FutureRepealSerial;
    ///<summary>
    ///业务功能码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string TradeCode;
    ///<summary>
    ///银行代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string BankId;
    ///<summary>
    ///银行分支机构代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string BankBranchId;
    ///<summary>
    ///期商代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///期商分支机构代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string BrokerBranchId;
    ///<summary>
    ///交易日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeDate;
    ///<summary>
    ///交易时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeTime;
    ///<summary>
    ///银行流水号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string BankSerial;
    ///<summary>
    ///交易系统日期 
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///银期平台消息流水号
    ///</summary>
    public int PlateSerial;
    ///<summary>
    ///最后分片标志
    ///</summary>
    public LastFragmentType LastFragment;
    ///<summary>
    ///会话号
    ///</summary>
    public int SessionId;
    ///<summary>
    ///客户姓名
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 51)]
    public string CustomerName;
    ///<summary>
    ///证件类型
    ///</summary>
    public IdCardTypeType IdCardType;
    ///<summary>
    ///证件号码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 51)]
    public string IdentifiedCardNo;
    ///<summary>
    ///客户类型
    ///</summary>
    public CustTypeType CustType;
    ///<summary>
    ///银行帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string BankAccount;
    ///<summary>
    ///银行密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string BankPassWord;
    ///<summary>
    ///投资者帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;
    ///<summary>
    ///期货密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Password;
    ///<summary>
    ///安装编号
    ///</summary>
    public int InstallId;
    ///<summary>
    ///期货公司流水号
    ///</summary>
    public int FutureSerial;
    ///<summary>
    ///用户标识
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///验证客户证件号码标志
    ///</summary>
    public YesNoIndicatorType VerifyCertNoFlag;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///转帐金额
    ///</summary>
    public double TradeAmount;
    ///<summary>
    ///期货可取金额
    ///</summary>
    public double FutureFetchAmount;
    ///<summary>
    ///费用支付标志
    ///</summary>
    public FeePayFlagType FeePayFlag;
    ///<summary>
    ///应收客户费用
    ///</summary>
    public double CustFee;
    ///<summary>
    ///应收期货公司费用
    ///</summary>
    public double BrokerFee;
    ///<summary>
    ///发送方给接收方的消息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
    public string Message;
    ///<summary>
    ///摘要
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 36)]
    public string Digest;
    ///<summary>
    ///银行帐号类型
    ///</summary>
    public BankAccTypeType BankAccType;
    ///<summary>
    ///渠道标志
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 3)]
    public string DeviceId;
    ///<summary>
    ///期货单位帐号类型
    ///</summary>
    public BankAccTypeType BankSecuAccType;
    ///<summary>
    ///期货公司银行编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string BrokerIdByBank;
    ///<summary>
    ///期货单位帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string BankSecuAcc;
    ///<summary>
    ///银行密码标志
    ///</summary>
    public PwdFlagType BankPwdFlag;
    ///<summary>
    ///期货资金密码核对标志
    ///</summary>
    public PwdFlagType SecuPwdFlag;
    ///<summary>
    ///交易柜员
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string OperNo;
    ///<summary>
    ///请求编号
    ///</summary>
    public int RequestId;
    ///<summary>
    ///交易Id
    ///</summary>
    public int TId;
    ///<summary>
    ///转账交易状态
    ///</summary>
    public TransferStatusType TransferStatus;
    ///<summary>
    ///错误代码
    ///</summary>
    public int ErrorId;
    ///<summary>
    ///错误信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 81)]
    public byte[] ErrorMsg;
    //[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    //public string ErrorMsg;
    ///<summary>
    ///长客户姓名
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 161)]
    public string LongCustomerName;
}
