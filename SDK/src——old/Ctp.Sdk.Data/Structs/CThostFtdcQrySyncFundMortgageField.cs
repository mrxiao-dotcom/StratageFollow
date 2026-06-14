using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询货币质押流水
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQrySyncFundMortgageField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///货币质押流水号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 15)]
    public string MortgageSeqNo;
}
