using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

///<summary>
///客户端认证响应
///</summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRspAuthenticateField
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
    /// 用户端产品信息
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string UserProductInfo;

    /// <summary>
    /// App代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string AppId;

    /// <summary>
    /// App类型
    /// </summary>
    public AppTypeType AppType;
}
