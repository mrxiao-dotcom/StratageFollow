using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 投资者品种RCAMS保证金
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorProdRCAMSMarginField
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
    /// 产品组合代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CombProductId;
    /// <summary>
    /// 投套标志
    /// </summary>
    public HedgeFlagType HedgeFlag;
    /// <summary>
    /// 商品群代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ProductGroupId;
    /// <summary>
    /// 品种组合前风险
    /// </summary>
    public double RiskBeforeDiscount;
    /// <summary>
    /// 同合约对冲风险
    /// </summary>
    public double IntraInstrRisk;
    /// <summary>
    /// 品种买持仓风险
    /// </summary>
    public double BPosRisk;
    /// <summary>
    /// 品种卖持仓风险
    /// </summary>
    public double SPosRisk;
    /// <summary>
    /// 品种内对冲风险
    /// </summary>
    public double IntraProdRisk;
    /// <summary>
    /// 品种净持仓风险
    /// </summary>
    public double NetRisk;
    /// <summary>
    /// 品种间对冲风险
    /// </summary>
    public double InterProdRisk;
    /// <summary>
    /// 空头期权风险调整
    /// </summary>
    public double ShortOptRiskAdj;
    /// <summary>
    /// 空头期权权利金
    /// </summary>
    public double OptionRoyalty;
    /// <summary>
    /// 大边组合平仓冻结保证金
    /// </summary>
    public double MMSACloseFrozenMargin;
    /// <summary>
    /// 策略组合平仓/行权冻结保证金
    /// </summary>
    public double CloseCombFrozenMargin;
    /// <summary>
    /// 平仓/行权冻结保证金
    /// </summary>
    public double CloseFrozenMargin;
    /// <summary>
    /// 大边组合开仓冻结保证金
    /// </summary>
    public double MMSAOpenFrozenMargin;
    /// <summary>
    /// 交割月期货开仓冻结保证金
    /// </summary>
    public double DeliveryOpenFrozenMargin;
    /// <summary>
    /// 开仓冻结保证金
    /// </summary>
    public double OpenFrozenMargin;
    /// <summary>
    /// 投资者冻结保证金
    /// </summary>
    public double UseFrozenMargin;
    /// <summary>
    /// 大边组合交易所持仓保证金
    /// </summary>
    public double MMSAExchMargin;
    /// <summary>
    /// 交割月期货交易所持仓保证金
    /// </summary>
    public double DeliveryExchMargin;
    /// <summary>
    /// 策略组合交易所保证金
    /// </summary>
    public double CombExchMargin;
    /// <summary>
    /// 交易所持仓保证金
    /// </summary>
    public double ExchMargin;
    /// <summary>
    /// 投资者持仓保证金
    /// </summary>
    public double UseMargin;
}
