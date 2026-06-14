using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///用户系统信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcUserSystemInfoField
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
    ///用户端系统内部信息长度
    ///</summary>
    public int ClientSystemInfoLen;
    ///<summary>
    ///用户端系统内部信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 273)]
    public string ClientSystemInfo;
    ///<summary>
    ///保留的无效字段(用户公网IP)
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string Reserve1;
    ///<summary>
    ///终端IP端口
    ///</summary>
    public int ClientIPPort;
    ///<summary>
    ///登录成功时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ClientLoginTime;
    ///<summary>
    ///App代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string ClientAppId;
    /// <summary>
    /// 用户公网IP
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string ClientPublicIP;
    /// <summary>
    /// 客户登录备注2
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 151)]
    public string ClientLoginRemark;
}
