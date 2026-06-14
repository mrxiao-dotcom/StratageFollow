using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

///<summary>
///生成的图片验证码信息
///</summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRspGenUserCaptchaField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;

    /// <summary>
    /// 用户代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;

    /// <summary>
    /// 图片信息长度
    /// </summary>
    public int CaptchaInfoLen;

    /// <summary>
    /// 图片信息
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2561)]
    public string CaptchaInfo;
}
