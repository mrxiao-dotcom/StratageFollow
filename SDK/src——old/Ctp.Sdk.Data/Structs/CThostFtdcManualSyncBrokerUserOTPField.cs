using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///手工同步用户动态令牌
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcManualSyncBrokerUserOTPField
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
    ///动态令牌类型
    ///</summary>
    public OTPTypeType OTPType;
    ///<summary>
    ///第一个动态密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string FirstOTP;
    ///<summary>
    ///第二个动态密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string SecondOTP;
}
