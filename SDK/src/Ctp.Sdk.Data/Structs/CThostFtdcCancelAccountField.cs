using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///银期销户信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcCancelAccountField
{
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
    ///性别
    ///</summary>
    public GenderType Gender;
    ///<summary>
    ///国家代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string CountryCode;
    ///<summary>
    ///客户类型
    ///</summary>
    public CustTypeType CustType;
    ///<summary>
    ///地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 101)]
    public string Address;
    ///<summary>
    ///邮编
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string ZipCode;
    ///<summary>
    ///电话号码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Telephone;
    ///<summary>
    ///手机
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string MobilePhone;
    ///<summary>
    ///传真
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Fax;
    ///<summary>
    ///电子邮件
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string EMail;
    ///<summary>
    ///资金账户状态
    ///</summary>
    public MoneyAccountStatusType MoneyAccountStatus;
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
    ///验证客户证件号码标志
    ///</summary>
    public YesNoIndicatorType VerifyCertNoFlag;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///汇钞标志
    ///</summary>
    public CashExchangeCodeType CashExchangeCode;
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
    ///交易Id
    ///</summary>
    public int TId;
    ///<summary>
    ///用户标识
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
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
