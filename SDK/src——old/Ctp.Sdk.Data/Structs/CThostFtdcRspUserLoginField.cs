using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

///<summary>
///用户登录应答
///</summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRspUserLoginField
{
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///登录成功时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string LoginTime;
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
    ///交易系统名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string SystemName;
    ///<summary>
    ///前置编号
    ///</summary>
    public int FrontId;
    ///<summary>
    ///会话编号
    ///</summary>
    public int SessionId;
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
    ///能源中心时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string INETime;
    /// <summary>
    /// 后台版本信息
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string SysVersion;
    /// <summary>
    /// 广期所时间
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string GFEXTime;
};
