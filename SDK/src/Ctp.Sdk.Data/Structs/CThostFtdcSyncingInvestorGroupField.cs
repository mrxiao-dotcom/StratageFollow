using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///正在同步中的投资者分组
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSyncingInvestorGroupField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者分组代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorGroupId;
    ///<summary>
    ///投资者分组名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string InvestorGroupName;
}
