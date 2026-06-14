using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///管理用户
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSuperUserField
{
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///用户名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string UserName;
    ///<summary>
    ///密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Password;
    ///<summary>
    ///是否活跃
    ///</summary>
    public int IsActive;
}
