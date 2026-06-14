using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///二级代理商信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSecAgentTradeInfoField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///境外中介机构资金帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string BrokerSecAgentId;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    ///<summary>
    ///二级代理商姓名
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 161)]
    public string LongCustomerName;
}
