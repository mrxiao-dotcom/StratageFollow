using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///用户权限
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcUserRightField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///客户权限类型
    ///</summary>
    public UserRightTypeType UserRightType;
    ///<summary>
    ///是否禁止
    ///</summary>
    public int IsForbidden;
}
