using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者商品群SPMM记录
/// </summary>
public class InvestorCommodityGroupSPMMMarginField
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
    /// 商品群代码
    /// </summary>
    public string CommodityGroupId { get; set; } = string.Empty;
    /// <summary>
    /// 优惠仓位应收保证金
    /// </summary>
    public double MarginBeforeDiscount { get; set; }
    /// <summary>
    /// 不优惠仓位应收保证金
    /// </summary>
    public double MarginNoDiscount { get; set; }
    /// <summary>
    /// 多头风险
    /// </summary>
    public double LongRisk { get; set; }
    /// <summary>
    /// 空头风险
    /// </summary>
    public double ShortRisk { get; set; }
    /// <summary>
    /// 商品群平仓冻结保证金
    /// </summary>
    public double CloseFrozenMargin { get; set; }
    /// <summary>
    /// SPMM跨品种优惠系数
    /// </summary>
    public double InterCommodityRate { get; set; }
    /// <summary>
    /// 商品群最小保证金比例
    /// </summary>
    public double MiniMarginRatio { get; set; }
    /// <summary>
    /// 投资者保证金和交易所保证金的比例
    /// </summary>
    public double AdjustRatio { get; set; }
    /// <summary>
    /// SPMM品种内优惠汇总
    /// </summary>
    public double IntraCommodityDiscount { get; set; }
    /// <summary>
    /// SPMM跨品种优惠
    /// </summary>
    public double InterCommodityDiscount { get; set; }
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin { get; set; }
    /// <summary>
    /// 投资者保证金
    /// </summary>
    public double InvestorMargin { get; set; }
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
    /// 默认构造函数
    /// </summary>
    public InvestorCommodityGroupSPMMMarginField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcInvestorCommodityGroupSPMMMarginField结构体</param>
    public InvestorCommodityGroupSPMMMarginField(CThostFtdcInvestorCommodityGroupSPMMMarginField field)
    {
        ExchangeId = field.ExchangeId;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        CommodityGroupId = field.CommodityGroupId;
        MarginBeforeDiscount = field.MarginBeforeDiscount;
        MarginNoDiscount = field.MarginNoDiscount;
        LongRisk = field.LongRisk;
        ShortRisk = field.ShortRisk;
        CloseFrozenMargin = field.CloseFrozenMargin;
        InterCommodityRate = field.InterCommodityRate;
        MiniMarginRatio = field.MiniMarginRatio;
        AdjustRatio = field.AdjustRatio;
        IntraCommodityDiscount = field.IntraCommodityDiscount;
        InterCommodityDiscount = field.InterCommodityDiscount;
        ExchMargin = field.ExchMargin;
        InvestorMargin = field.InvestorMargin;
        FrozenCommission = field.FrozenCommission;
        Commission = field.Commission;
        FrozenCash = field.FrozenCash;
        CashIn = field.CashIn;
        StrikeFrozenMargin = field.StrikeFrozenMargin;
    }
}