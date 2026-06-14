using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///期权交易成本
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcOptionInstrTradeCostField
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
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///投机套保标志
    ///</summary>
    public HedgeFlagType HedgeFlag;
    ///<summary>
    ///期权合约保证金不变部分
    ///</summary>
    public double FixedMargin;
    ///<summary>
    ///期权合约最小保证金
    ///</summary>
    public double MiniMargin;
    ///<summary>
    ///期权合约权利金
    ///</summary>
    public double Royalty;
    ///<summary>
    ///交易所期权合约保证金不变部分
    ///</summary>
    public double ExchFixedMargin;
    ///<summary>
    ///交易所期权合约最小保证金
    ///</summary>
    public double ExchMiniMargin;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
