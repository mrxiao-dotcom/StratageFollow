using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

///<summary>
///响应信息
///</summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRspInfoField
{
    /// <summary>
    /// 错误代码
    /// </summary>
    public int ErrorId;

    /// <summary>
    /// 错误信息
    /// </summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 81)]
    public byte[] ErrorMsg;
    //[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    //public string ErrorMsg;
}
