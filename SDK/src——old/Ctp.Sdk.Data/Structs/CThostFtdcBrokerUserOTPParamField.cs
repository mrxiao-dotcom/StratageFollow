using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///用户动态令牌参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerUserOTPParamField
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
    ///动态令牌提供商
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2)]
    public string OTPVendorsId;
    ///<summary>
    ///动态令牌序列号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string SerialNumber;
    ///<summary>
    ///令牌密钥
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string AuthKey;
    ///<summary>
    ///漂移值
    ///</summary>
    public int LastDrift;
    ///<summary>
    ///成功值
    ///</summary>
    public int LastSuccess;
    ///<summary>
    ///动态令牌类型
    ///</summary>
    public OTPTypeType OTPType;
}
