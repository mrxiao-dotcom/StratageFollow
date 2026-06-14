using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///用户发出带图形验证码的登录请求请求
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcReqUserLoginWithCaptchaField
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
    ///<summary>
    ///密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Password;
    ///<summary>
    ///用户端产品信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string UserProductInfo;
    ///<summary>
    ///接口端产品信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string InterfaceProductInfo;
    ///<summary>
    ///协议信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ProtocolInfo;
    ///<summary>
    ///Mac地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string MacAddress;
    /// <summary>
    /// 保留的无效字段(终端IP地址)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///登录备注
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 36)]
    public string LoginRemark;
    ///<summary>
    ///图形验证码的文字内容
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Captcha;
    ///<summary>
    ///终端IP端口
    ///</summary>
    public int ClientIPPort;
    /// <summary>
    ///终端IP地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string ClientIPAddress;
}
