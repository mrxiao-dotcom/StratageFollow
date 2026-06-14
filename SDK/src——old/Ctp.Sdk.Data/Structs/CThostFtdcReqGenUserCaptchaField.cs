using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///用户发出获取安全安全登陆方法请求
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcReqGenUserCaptchaField
{
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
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
}
