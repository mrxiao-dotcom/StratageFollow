using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询银行资金请求，TradeCode=204002
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTransferQryBankReqField
{
    ///<summary>
    ///期货资金账户
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string FutureAccount;
    ///<summary>
    ///密码标志
    ///</summary>
    public FuturePwdFlagType FuturePwdFlag;
    ///<summary>
    ///密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string FutureAccPwd;
    ///<summary>
    ///币种：RMB-人民币 USD-美圆 HKD-港元
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyCode;
}
