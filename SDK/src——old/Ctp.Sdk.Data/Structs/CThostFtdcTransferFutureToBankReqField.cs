using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///期货资金转银行请求，TradeCode=202002
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTransferFutureToBankReqField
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
    ///转账金额
    ///</summary>
    public double TradeAmt;
    ///<summary>
    ///客户手续费
    ///</summary>
    public double CustFee;
    ///<summary>
    ///币种：RMB-人民币 USD-美圆 HKD-港元
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyCode;
}
