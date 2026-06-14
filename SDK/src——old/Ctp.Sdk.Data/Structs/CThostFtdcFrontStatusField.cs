using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///前置状态
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcFrontStatusField
{
    ///<summary>
    ///前置编号
    ///</summary>
    public int FrontId;
    ///<summary>
    ///上次报告日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string LastReportDate;
    ///<summary>
    ///上次报告时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string LastReportTime;
    ///<summary>
    ///是否活跃
    ///</summary>
    public int IsActive;
}
