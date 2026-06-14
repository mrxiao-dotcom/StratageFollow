using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///登录信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcLoginInfoField
{
    ///<summary>
    ///前置编号
    ///</summary>
    public int FrontId;
    ///<summary>
    ///会话编号
    ///</summary>
    public int SessionId;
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
    ///登录日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string LoginDate;
    ///<summary>
    ///登录时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string LoginTime;
    /// <summary>
    /// 保留的无效字段(IP地址)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string Reserve1;    //6.5.1以上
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
    ///系统名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string SystemName;
    ///<summary>
    ///密码,已弃用
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string PasswordDeprecated;
    ///<summary>
    ///最大报单引用
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string MaxOrderRef;
    ///<summary>
    ///上期所时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string SHFETime;
    ///<summary>
    ///大商所时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string DCETime;
    ///<summary>
    ///郑商所时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CZCETime;
    ///<summary>
    ///中金所时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string FFEXTime;
    ///<summary>
    ///Mac地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string MacAddress;
    ///<summary>
    ///动态密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string OneTimePassword;
    ///<summary>
    ///能源中心时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string INETime;
    ///<summary>
    ///查询时是否需要流控
    ///</summary>
    public int IsQryControl;
    ///<summary>
    ///登录备注
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 36)]
    public string LoginRemark;
    ///<summary>
    ///密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Password;
    ///<summary>
    ///IP地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string IPAddress;
}
