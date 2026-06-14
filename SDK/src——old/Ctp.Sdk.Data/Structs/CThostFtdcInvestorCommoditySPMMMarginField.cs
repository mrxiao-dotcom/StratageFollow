using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// 投资者商品组SPMM记录
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorCommoditySPMMMarginField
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
    /// 商品组代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CommodityId;
    /// <summary>
    /// 优惠仓位应收保证金
    /// </summary>
    public double MarginBeforeDiscount;
    /// <summary>
    /// 不优惠仓位应收保证金
    /// </summary>
    public double MarginNoDiscount;
    /// <summary>
    /// 多头实仓风险
    /// </summary>
    public double LongPosRisk;
    /// <summary>
    /// 多头开仓冻结风险
    /// </summary>
    public double LongOpenFrozenRisk;
    /// <summary>
    /// 多头被平冻结风险
    /// </summary>
    public double LongCloseFrozenRisk;
    /// <summary>
    /// 空头实仓风险
    /// </summary>
    public double ShortPosRisk;
    /// <summary>
    /// 空头开仓冻结风险
    /// </summary>
    public double ShortOpenFrozenRisk;
    /// <summary>
    /// 空头被平冻结风险
    /// </summary>
    public double ShortCloseFrozenRisk;
    /// <summary>
    /// SPMM品种内跨期优惠系数
    /// </summary>
    public double IntraCommodityRate;
    /// <summary>
    /// SPMM期权优惠系数
    /// </summary>
    public double OptionDiscountRate;
    /// <summary>
    /// 实仓对冲优惠金额
    /// </summary>
    public double PosDiscount;
    /// <summary>
    /// 开仓报单对冲优惠金额
    /// </summary>
    public double OpenFrozenDiscount;
    /// <summary>
    /// 品种风险净头
    /// </summary>
    public double NetRisk;
    /// <summary>
    /// 平仓冻结保证金
    /// </summary>
    public double CloseFrozenMargin;
    /// <summary>
    /// 冻结的手续费
    /// </summary>
    public double FrozenCommission;
    /// <summary>
    /// 手续费
    /// </summary>
    public double Commission;
    /// <summary>
    /// 冻结的资金
    /// </summary>
    public double FrozenCash;
    /// <summary>
    /// 资金差额
    /// </summary>
    public double CashIn;
    /// <summary>
    /// 行权冻结资金
    /// </summary>
    public double StrikeFrozenMargin;
}
