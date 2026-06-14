using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///灾备中心交易权限
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcUserRightsAssignField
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
    ///<summary>
    ///交易中心代码
    ///</summary>
    public int DRIdentityId;
}
