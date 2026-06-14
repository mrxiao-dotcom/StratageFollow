using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 前置信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcFrontInfoField
{
    /// <summary>
    /// 前置地址
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 101)]
    public string FrontAddr;
    /// <summary>
    /// 查询流控
    /// </summary>
    public int QryFreq;
    /// <summary>
    /// FTD流控
    /// </summary>
    public int FTDPkgFreq;
}
