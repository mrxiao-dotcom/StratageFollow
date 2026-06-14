using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询管理用户功能权限
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQrySuperUserFunctionField
{
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
}
