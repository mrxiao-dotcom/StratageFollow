using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询二级代理商资金校验模式
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQrySecAgentCheckModeField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
}
