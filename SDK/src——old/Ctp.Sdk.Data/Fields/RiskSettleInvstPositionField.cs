using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者风险结算持仓
/// </summary>
public class RiskSettleInvstPositionField
{
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 持仓多空方向
    /// </summary>
    public PosiDirectionType PosiDirection { get; set; }
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 持仓日期
    /// </summary>
    public PositionDateType PositionDate { get; set; }
    /// <summary>
    /// 上日持仓
    /// </summary>
    public int YdPosition { get; set; }
    /// <summary>
    /// 今日持仓
    /// </summary>
    public int Position { get; set; }
    /// <summary>
    /// 多头冻结
    /// </summary>
    public int LongFrozen { get; set; }
    /// <summary>
    /// 空头冻结
    /// </summary>
    public int ShortFrozen { get; set; }
    /// <summary>
    /// 开仓冻结金额
    /// </summary>
    public double LongFrozenAmount { get; set; }
    /// <summary>
    /// 开仓冻结金额
    /// </summary>
    public double ShortFrozenAmount { get; set; }
    /// <summary>
    /// 开仓量
    /// </summary>
    public int OpenVolume { get; set; }
    /// <summary>
    /// 平仓量
    /// </summary>
    public int CloseVolume { get; set; }
    /// <summary>
    /// 开仓金额
    /// </summary>
    public double OpenAmount { get; set; }
    /// <summary>
    /// 平仓金额
    /// </summary>
    public double CloseAmount { get; set; }
    /// <summary>
    /// 持仓成本
    /// </summary>
    public double PositionCost { get; set; }
    /// <summary>
    /// 上次占用的保证金
    /// </summary>
    public double PreMargin { get; set; }
    /// <summary>
    /// 占用的保证金
    /// </summary>
    public double UseMargin { get; set; }
    /// <summary>
    /// 冻结的保证金
    /// </summary>
    public double FrozenMargin { get; set; }
    /// <summary>
    /// 冻结的资金
    /// </summary>
    public double FrozenCash { get; set; }
    /// <summary>
    /// 冻结的手续费
    /// </summary>
    public double FrozenCommission { get; set; }
    /// <summary>
    /// 资金差额
    /// </summary>
    public double CashIn { get; set; }
    /// <summary>
    /// 手续费
    /// </summary>
    public double Commission { get; set; }
    /// <summary>
    /// 平仓盈亏
    /// </summary>
    public double CloseProfit { get; set; }
    /// <summary>
    /// 持仓盈亏
    /// </summary>
    public double PositionProfit { get; set; }
    /// <summary>
    /// 上次结算价
    /// </summary>
    public double PreSettlementPrice { get; set; }
    /// <summary>
    /// 本次结算价
    /// </summary>
    public double SettlementPrice { get; set; }
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 开仓成本
    /// </summary>
    public double OpenCost { get; set; }
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchangeMargin { get; set; }
    /// <summary>
    /// 组合成交形成的持仓
    /// </summary>
    public int CombPosition { get; set; }
    /// <summary>
    /// 组合多头冻结
    /// </summary>
    public int CombLongFrozen { get; set; }
    /// <summary>
    /// 组合空头冻结
    /// </summary>
    public int CombShortFrozen { get; set; }
    /// <summary>
    /// 逐日盯市平仓盈亏
    /// </summary>
    public double CloseProfitByDate { get; set; }
    /// <summary>
    /// 逐笔对冲平仓盈亏
    /// </summary>
    public double CloseProfitByTrade { get; set; }
    /// <summary>
    /// 今日持仓
    /// </summary>
    public int TodayPosition { get; set; }
    /// <summary>
    /// 保证金率
    /// </summary>
    public double MarginRateByMoney { get; set; }
    /// <summary>
    /// 保证金率(按手数)
    /// </summary>
    public double MarginRateByVolume { get; set; }
    /// <summary>
    /// 执行冻结
    /// </summary>
    public int StrikeFrozen { get; set; }
    /// <summary>
    /// 执行冻结金额
    /// </summary>
    public double StrikeFrozenAmount { get; set; }
    /// <summary>
    /// 放弃执行冻结
    /// </summary>
    public int AbandonFrozen { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 执行冻结的昨仓
    /// </summary>
    public int YdStrikeFrozen { get; set; }
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 持仓成本差值
    /// </summary>
    public double PositionCostOffset { get; set; }
    /// <summary>
    /// tas持仓手数
    /// </summary>
    public int TasPosition { get; set; }
    /// <summary>
    /// tas持仓成本
    /// </summary>
    public double TasPositionCost { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public RiskSettleInvstPositionField() { }

    /// <summary>
    /// 构造函数，转换补全数据
    /// </summary>
    /// <param name="riskSettleInvstPosition">投资者风险结算持仓信息</param>
    public RiskSettleInvstPositionField(CThostFtdcRiskSettleInvstPositionField riskSettleInvstPosition)
    {
        InstrumentId = riskSettleInvstPosition.InstrumentId;
        BrokerId = riskSettleInvstPosition.BrokerId;
        InvestorId = riskSettleInvstPosition.InvestorId;
        PosiDirection = riskSettleInvstPosition.PosiDirection;
        HedgeFlag = riskSettleInvstPosition.HedgeFlag;
        PositionDate = riskSettleInvstPosition.PositionDate;
        YdPosition = riskSettleInvstPosition.YdPosition;
        Position = riskSettleInvstPosition.Position;
        LongFrozen = riskSettleInvstPosition.LongFrozen;
        ShortFrozen = riskSettleInvstPosition.ShortFrozen;
        LongFrozenAmount = riskSettleInvstPosition.LongFrozenAmount;
        ShortFrozenAmount = riskSettleInvstPosition.ShortFrozenAmount;
        OpenVolume = riskSettleInvstPosition.OpenVolume;
        CloseVolume = riskSettleInvstPosition.CloseVolume;
        OpenAmount = riskSettleInvstPosition.OpenAmount;
        CloseAmount = riskSettleInvstPosition.CloseAmount;
        PositionCost = riskSettleInvstPosition.PositionCost;
        PreMargin = riskSettleInvstPosition.PreMargin;
        UseMargin = riskSettleInvstPosition.UseMargin;
        FrozenMargin = riskSettleInvstPosition.FrozenMargin;
        FrozenCash = riskSettleInvstPosition.FrozenCash;
        FrozenCommission = riskSettleInvstPosition.FrozenCommission;
        CashIn = riskSettleInvstPosition.CashIn;
        Commission = riskSettleInvstPosition.Commission;
        CloseProfit = riskSettleInvstPosition.CloseProfit;
        PositionProfit = riskSettleInvstPosition.PositionProfit;
        PreSettlementPrice = riskSettleInvstPosition.PreSettlementPrice;
        SettlementPrice = riskSettleInvstPosition.SettlementPrice;
        TradingDay = riskSettleInvstPosition.TradingDay;
        SettlementId = riskSettleInvstPosition.SettlementId;
        OpenCost = riskSettleInvstPosition.OpenCost;
        ExchangeMargin = riskSettleInvstPosition.ExchangeMargin;
        CombPosition = riskSettleInvstPosition.CombPosition;
        CombLongFrozen = riskSettleInvstPosition.CombLongFrozen;
        CombShortFrozen = riskSettleInvstPosition.CombShortFrozen;
        CloseProfitByDate = riskSettleInvstPosition.CloseProfitByDate;
        CloseProfitByTrade = riskSettleInvstPosition.CloseProfitByTrade;
        TodayPosition = riskSettleInvstPosition.TodayPosition;
        MarginRateByMoney = riskSettleInvstPosition.MarginRateByMoney;
        MarginRateByVolume = riskSettleInvstPosition.MarginRateByVolume;
        StrikeFrozen = riskSettleInvstPosition.StrikeFrozen;
        StrikeFrozenAmount = riskSettleInvstPosition.StrikeFrozenAmount;
        AbandonFrozen = riskSettleInvstPosition.AbandonFrozen;
        ExchangeId = riskSettleInvstPosition.ExchangeId;
        YdStrikeFrozen = riskSettleInvstPosition.YdStrikeFrozen;
        InvestUnitId = riskSettleInvstPosition.InvestUnitId;
        PositionCostOffset = riskSettleInvstPosition.PositionCostOffset;
        TasPosition = riskSettleInvstPosition.TasPosition;
        TasPositionCost = riskSettleInvstPosition.TasPositionCost;
    }
}
