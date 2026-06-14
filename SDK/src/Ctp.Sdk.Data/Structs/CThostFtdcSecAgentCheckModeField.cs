using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///二级代理商资金校验模式
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSecAgentCheckModeField
{
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///币种
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///境外中介机构资金帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string BrokerSecAgentId;
    ///<summary>
    ///是否需要校验自己的资金账户
    ///</summary>
    public int CheckSelfAccount;
}
