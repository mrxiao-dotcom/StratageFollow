using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///经纪公司用户
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerUserField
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
    ///用户名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string UserName;
    ///<summary>
    ///用户类型
    ///</summary>
    public UserTypeType UserType;
    ///<summary>
    ///是否活跃
    ///</summary>
    public int IsActive;
    ///<summary>
    ///是否使用令牌
    ///</summary>
    public int IsUsingOTP;
    ///<summary>
    ///是否强制终端认证
    ///</summary>
    public int IsAuthForce;
}
