using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///银期转账交易流水表
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTransferSerialField
{
    ///<summary>
    ///平台流水号
    ///</summary>
    public int PlateSerial;
    ///<summary>
    ///交易发起方日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeDate;
    ///<summary>
    ///交易日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///交易时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeTime;
    ///<summary>
    ///交易代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string TradeCode;
    ///<summary>
    ///会话编号
    ///</summary>
    public int SessionId;
    ///<summary>
    ///银行编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string BankId;
    ///<summary>
    ///银行分支机构编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string BankBranchId;
    ///<summary>
    ///银行帐号类型
    ///</summary>
    public BankAccTypeType BankAccType;
    ///<summary>
    ///银行帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string BankAccount;
    ///<summary>
    ///银行流水号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string BankSerial;
    ///<summary>
    ///期货公司编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///期商分支机构代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string BrokerBranchId;
    ///<summary>
    ///期货公司帐号类型
    ///</summary>
    public FutureAccTypeType FutureAccType;
    ///<summary>
    ///投资者帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    ///<summary>
    ///期货公司流水号
    ///</summary>
    public int FutureSerial;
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
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///交易金额
    ///</summary>
    public double TradeAmount;
    ///<summary>
    ///应收客户费用
    ///</summary>
    public double CustFee;
    ///<summary>
    ///应收期货公司费用
    ///</summary>
    public double BrokerFee;
    ///<summary>
    ///有效标志
    ///</summary>
    public AvailabilityFlagType AvailabilityFlag;
    ///<summary>
    ///操作员
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string OperatorCode;
    ///<summary>
    ///新银行帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string BankNewAccount;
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
}
