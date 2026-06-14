using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询银行资金请求响应
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTransferQryBankRspField
{
    ///<summary>
    ///响应代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string RetCode;
    ///<summary>
    ///响应信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
    public string RetInfo;
    ///<summary>
    ///资金账户
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string FutureAccount;
    ///<summary>
    ///银行余额
    ///</summary>
    public double TradeAmt;
    ///<summary>
    ///银行可用余额
    ///</summary>
    public double UseAmt;
    ///<summary>
    ///银行可取余额
    ///</summary>
    public double FetchAmt;
    ///<summary>
    ///币种
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyCode;
}
