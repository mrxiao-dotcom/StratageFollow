using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RCAMS策略组合持仓
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRCAMSInvestorCombPositionField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    /// <summary>
    /// 投资者代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    /// <summary>
    /// 合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    /// <summary>
    /// 投套标志
    /// </summary>
    public HedgeFlagType HedgeFlag;
    /// <summary>
    /// 持仓多空方向
    /// </summary>
    public PosiDirectionType PosiDirection;
    /// <summary>
    /// 组合合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string CombInstrumentId;
    /// <summary>
    /// 单腿编号
    /// </summary>
    public int LegId;
    /// <summary>
    /// 交易所组合合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ExchangeInstId;
    /// <summary>
    /// 持仓量
    /// </summary>
    public int TotalAmt;
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin;
    /// <summary>
    /// 投资者保证金
    /// </summary>
    public double Margin;
}
