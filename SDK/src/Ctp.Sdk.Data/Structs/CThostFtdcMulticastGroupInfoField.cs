using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///UDP组播组信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMulticastGroupInfoField
{
    ///<summary>
    ///组播组IP地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string GroupIP;
    ///<summary>
    ///组播组IP端口
    ///</summary>
    public int GroupPort;
    ///<summary>
    ///源地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string SourceIP;
}
