using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///经纪公司用户功能权限
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerUserFunctionField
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
    ///经纪公司功能代码
    ///</summary>
    public BrokerFunctionCodeType BrokerFunctionCode;
}
