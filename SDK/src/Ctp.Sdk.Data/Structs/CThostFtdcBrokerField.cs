using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///经纪公司
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///经纪公司简称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string BrokerAbbr;
    ///<summary>
    ///经纪公司名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string BrokerName;
    ///<summary>
    ///是否活跃
    ///</summary>
    public int IsActive;
}
