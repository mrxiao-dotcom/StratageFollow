using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者商品组SPMM记录
/// </summary>
public class InvestorCommoditySPMMMarginField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 商品组代码
    /// </summary>
    public string CommodityId { get; set; } = string.Empty;
    /// <summary>
    /// 优惠仓位应收保证金
    /// </summary>
    public double MarginBeforeDiscount { get; set; }
    /// <summary>
    /// 不优惠仓位应收保证金
    /// </summary>
    public double MarginNoDiscount { get; set; }
    /// <summary>
    /// 多头实仓风险
    /// </summary>
    public double LongPosRisk { get; set; }
    /// <summary>
    /// 多头开仓冻结风险
    /// </summary>
    public double LongOpenFrozenRisk { get; set; }
    /// <summary>
    /// 多头被平冻结风险
    /// </summary>
    public double LongCloseFrozenRisk { get; set; }
    /// <summary>
    /// 空头实仓风险
    /// </summary>
    public double ShortPosRisk { get; set; }
    /// <summary>
    /// 空头开仓冻结风险
    /// </summary>
    public double ShortOpenFrozenRisk { get; set; }
    /// <summary>
    /// 空头被平冻结风险
    /// </summary>
    public double ShortCloseFrozenRisk { get; set; }
    /// <summary>
    /// SPMM品种内跨期优惠系数
    /// </summary>
    public double IntraCommodityRate { get; set; }
    /// <summary>
    /// SPMM期权优惠系数
    /// </summary>
    public double OptionDiscountRate { get; set; }
    /// <summary>
    /// 实仓对冲优惠金额
    /// </summary>
    public double PosDiscount { get; set; }
    /// <summary>
    /// 开仓报单对冲优惠金额
    /// </summary>
    public double OpenFrozenDiscount { get; set; }
    /// <summary>
    /// 品种风险净头
    /// </summary>
    public double NetRisk { get; set; }
    /// <summary>
    /// 平仓冻结保证金
    /// </summary>
    public double CloseFrozenMargin { get; set; }
    /// <summary>
    /// 冻结的手续费
    /// </summary>
    public double FrozenCommission { get; set; }
    /// <summary>
    /// 手续费
    /// </summary>
    public double Commission { get; set; }
    /// <summary>
    /// 冻结的资金
    /// </summary>
    public double FrozenCash { get; set; }
    /// <summary>
    /// 资金差额
    /// </summary>
    public double CashIn { get; set; }
    /// <summary>
    /// 行权冻结资金
    /// </summary>
    public double StrikeFrozenMargin { get; set; }
    /// <summary>
    /// 构造函数
    /// </summary>
    public InvestorCommoditySPMMMarginField() { }
    /// <summary>
    /// 构造函数
    /// </summary>
    public InvestorCommoditySPMMMarginField(CThostFtdcInvestorCommoditySPMMMarginField field)
    {
        ExchangeId = field.ExchangeId;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        CommodityId = field.CommodityId;
        MarginBeforeDiscount = field.MarginBeforeDiscount;
        MarginNoDiscount = field.MarginNoDiscount;
        LongPosRisk = field.LongPosRisk;
        LongOpenFrozenRisk = field.LongOpenFrozenRisk;
        LongCloseFrozenRisk = field.LongCloseFrozenRisk;
        ShortPosRisk = field.ShortPosRisk;
        ShortOpenFrozenRisk = field.ShortOpenFrozenRisk;
        ShortCloseFrozenRisk = field.ShortCloseFrozenRisk;
        IntraCommodityRate = field.IntraCommodityRate;
        OptionDiscountRate = field.OptionDiscountRate;
        PosDiscount = field.PosDiscount;
        OpenFrozenDiscount = field.OpenFrozenDiscount;
        NetRisk = field.NetRisk;
        CloseFrozenMargin = field.CloseFrozenMargin;
        FrozenCommission = field.FrozenCommission;
        Commission = field.Commission;
        FrozenCash = field.FrozenCash;
        CashIn = field.CashIn;
        StrikeFrozenMargin = field.StrikeFrozenMargin;
    }
}
