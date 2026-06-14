using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询银行交易明细请求响应
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTransferQryDetailRspField
{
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
    ///交易代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string TradeCode;
    ///<summary>
    ///期货流水号
    ///</summary>
    public int FutureSerial;
    ///<summary>
    ///期货公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string FutureId;
    ///<summary>
    ///资金帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 22)]
    public string FutureAccount;
    ///<summary>
    ///银行流水号
    ///</summary>
    public int BankSerial;
    ///<summary>
    ///银行代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string BankId;
    ///<summary>
    ///银行分中心代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string BankBrchId;
    ///<summary>
    ///银行账号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string BankAccount;
    ///<summary>
    ///证件号码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string CertCode;
    ///<summary>
    ///货币代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyCode;
    ///<summary>
    ///发生金额
    ///</summary>
    public double TxAmount;
    ///<summary>
    ///有效标志
    ///</summary>
    public TransferValidFlagType Flag;
}
