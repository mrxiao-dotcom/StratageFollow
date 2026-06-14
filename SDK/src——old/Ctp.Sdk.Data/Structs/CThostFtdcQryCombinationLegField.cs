using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询组合合约分腿
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryCombinationLegField
{
    ///<summary>
    ///组合合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string CombInstrumentId;
    ///<summary>
    ///单腿编号
    ///</summary>
    public int LegId;
    ///<summary>
    ///单腿合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string LegInstrumentId;
}
