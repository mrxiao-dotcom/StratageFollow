using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///客户端认证信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcAuthenticationInfoField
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
    ///用户端产品信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string UserProductInfo;
    ///<summary>
    ///认证信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
    public string AuthInfo;
    ///<summary>
    ///是否为认证结果
    ///</summary>
    public int IsResult;
    ///<summary>
    ///App代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string AppId;
    ///<summary>
    ///App类型
    ///1:直连的投资者
    ///2:为每个投资者都创建连接的中继
    ///3:所有投资者共享一个操作员连接的中继
    ///4:未知
    ///</summary>
    public AppTypeType AppType;
    /// <summary>
    /// 保留的无效字段(终端IP地址)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///终端IP地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string ClientIPAddress;
}
