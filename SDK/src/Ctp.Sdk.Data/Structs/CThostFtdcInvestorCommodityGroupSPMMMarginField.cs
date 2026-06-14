using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 投资者商品群SPMM记录
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorCommodityGroupSPMMMarginField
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
    /// 商品群代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CommodityGroupId;
    /// <summary>
    /// 优惠仓位应收保证金
    /// </summary>
    public double MarginBeforeDiscount;
    /// <summary>
    /// 不优惠仓位应收保证金
    /// </summary>
    public double MarginNoDiscount;
    /// <summary>
    /// 多头风险
    /// </summary>
    public double LongRisk;
    /// <summary>
    /// 空头风险
    /// </summary>
    public double ShortRisk;
    /// <summary>
    /// 商品群平仓冻结保证金
    /// </summary>
    public double CloseFrozenMargin;
    /// <summary>
    /// SPMM跨品种优惠系数
    /// </summary>
    public double InterCommodityRate;
    /// <summary>
    /// 商品群最小保证金比例
    /// </summary>
    public double MiniMarginRatio;
    /// <summary>
    /// 投资者保证金和交易所保证金的比例
    /// </summary>
    public double AdjustRatio;
    /// <summary>
    /// SPMM品种内优惠汇总
    /// </summary>
    public double IntraCommodityDiscount;
    /// <summary>
    /// SPMM跨品种优惠
    /// </summary>
    public double InterCommodityDiscount;
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin;
    /// <summary>
    /// 投资者保证金
    /// </summary>
    public double InvestorMargin;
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
