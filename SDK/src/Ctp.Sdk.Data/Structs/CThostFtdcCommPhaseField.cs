using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///通讯阶段
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcCommPhaseField
{
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///通讯时段编号
    ///</summary>
    public short CommPhaseNo;
    ///<summary>
    ///系统编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string SystemId;
}
