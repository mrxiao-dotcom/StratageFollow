using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者品种/跨品种保证金
/// </summary>
public class InvestorProductGroupMarginField
{
    /// <summary>
    /// 品种/跨品种标示
    /// </summary>
    public string ProductGroupId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 冻结的保证金
    /// </summary>
    public double FrozenMargin { get; set; }
    /// <summary>
    /// 多头冻结的保证金
    /// </summary>
    public double LongFrozenMargin { get; set; }
    /// <summary>
    /// 空头冻结的保证金
    /// </summary>
    public double ShortFrozenMargin { get; set; }
    /// <summary>
    /// 占用的保证金
    /// </summary>
    public double UseMargin { get; set; }
    /// <summary>
    /// 多头保证金
    /// </summary>
    public double LongUseMargin { get; set; }
    /// <summary>
    /// 空头保证金
    /// </summary>
    public double ShortUseMargin { get; set; }
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin { get; set; }
    /// <summary>
    /// 交易所多头保证金
    /// </summary>
    public double LongExchMargin { get; set; }
    /// <summary>
    /// 交易所空头保证金
    /// </summary>
    public double ShortExchMargin { get; set; }
    /// <summary>
    /// 平仓盈亏
    /// </summary>
    public double CloseProfit { get; set; }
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
    /// 持仓盈亏
    /// </summary>
    public double PositionProfit { get; set; }
    /// <summary>
    /// 折抵总金额
    /// </summary>
    public double OffsetAmount { get; set; }
    /// <summary>
    /// 多头折抵总金额
    /// </summary>
    public double LongOffsetAmount { get; set; }
    /// <summary>
    /// 空头折抵总金额
    /// </summary>
    public double ShortOffsetAmount { get; set; }
    /// <summary>
    /// 交易所折抵总金额
    /// </summary>
    public double ExchOffsetAmount { get; set; }
    /// <summary>
    /// 交易所多头折抵总金额
    /// </summary>
    public double LongExchOffsetAmount { get; set; }
    /// <summary>
    /// 交易所空头折抵总金额
    /// </summary>
    public double ShortExchOffsetAmount { get; set; }
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public InvestorProductGroupMarginField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInvestorProductGroupMarginField创建InvestorProductGroupMarginField
    /// </summary>
    /// <param name="margin">CThostFtdcInvestorProductGroupMarginField</param>
    public InvestorProductGroupMarginField(CThostFtdcInvestorProductGroupMarginField margin)
    {
        ProductGroupId = margin.ProductGroupId;
        BrokerId = margin.BrokerId;
        InvestorId = margin.InvestorId;
        TradingDay = margin.TradingDay;
        SettlementId = margin.SettlementId;
        FrozenMargin = margin.FrozenMargin;
        LongFrozenMargin = margin.LongFrozenMargin;
        ShortFrozenMargin = margin.ShortFrozenMargin;
        UseMargin = margin.UseMargin;
        LongUseMargin = margin.LongUseMargin;
        ShortUseMargin = margin.ShortUseMargin;
        ExchMargin = margin.ExchMargin;
        LongExchMargin = margin.LongExchMargin;
        ShortExchMargin = margin.ShortExchMargin;
        CloseProfit = margin.CloseProfit;
        FrozenCommission = margin.FrozenCommission;
        Commission = margin.Commission;
        FrozenCash = margin.FrozenCash;
        CashIn = margin.CashIn;
        PositionProfit = margin.PositionProfit;
        OffsetAmount = margin.OffsetAmount;
        LongOffsetAmount = margin.LongOffsetAmount;
        ShortOffsetAmount = margin.ShortOffsetAmount;
        ExchOffsetAmount = margin.ExchOffsetAmount;
        LongExchOffsetAmount = margin.LongExchOffsetAmount;
        ShortExchOffsetAmount = margin.ShortExchOffsetAmount;
        HedgeFlag = margin.HedgeFlag;
        ExchangeId = margin.ExchangeId;
        InvestUnitId = margin.InvestUnitId;
    }
}
