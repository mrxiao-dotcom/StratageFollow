using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///App客户端权限分配
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcAppIdAuthAssignField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///App代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string AppId;
    ///<summary>
    ///交易中心代码
    ///</summary>
    public int DRIdentityId;
}
