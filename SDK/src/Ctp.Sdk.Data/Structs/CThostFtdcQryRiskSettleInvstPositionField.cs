using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// 投资者风险结算持仓查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryRiskSettleInvstPositionField
{
    /// <summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
