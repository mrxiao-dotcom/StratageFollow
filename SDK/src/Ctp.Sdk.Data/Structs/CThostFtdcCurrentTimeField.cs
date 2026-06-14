using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///当前时间
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcCurrentTimeField
{
    ///<summary>
    ///当前日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CurrDate;
    ///<summary>
    ///当前时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CurrTime;
    ///<summary>
    ///当前时间（毫秒）
    ///</summary>
    public int CurrMillisec;
    ///<summary>
    ///业务日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ActionDay;
}
