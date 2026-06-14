using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///货币质押同步
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSyncFundMortgageField
{
    ///<summary>
    ///货币质押流水号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 15)]
    public string MortgageSeqNo;
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    ///<summary>
    ///源币种
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string FromCurrencyId;
    ///<summary>
    ///质押金额
    ///</summary>
    public double MortgageAmount;
    ///<summary>
    ///目标币种
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string ToCurrencyId;
}
