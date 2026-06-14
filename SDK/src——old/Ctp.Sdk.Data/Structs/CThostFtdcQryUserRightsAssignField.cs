using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询用户下单权限分配表
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryUserRightsAssignField
{
    ///<summary>
    ///应用单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
}
