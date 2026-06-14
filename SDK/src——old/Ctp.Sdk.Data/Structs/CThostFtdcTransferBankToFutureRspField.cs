using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///银行资金转期货请求响应
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTransferBankToFutureRspField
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
    ///转帐金额
    ///</summary>
    public double TradeAmt;
    ///<summary>
    ///应收客户手续费
    ///</summary>
    public double CustFee;
    ///<summary>
    ///币种
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyCode;
}
