using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者组合持仓明细
/// </summary>
public class InvestorPositionCombineDetailField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 开仓日期
    /// </summary>
    public string OpenDate { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 组合编号
    /// </summary>
    public string ComTradeId { get; set; } = string.Empty;
    /// <summary>
    /// 撮合编号
    /// </summary>
    public string TradeId { get; set; } = string.Empty;
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 买卖
    /// </summary>
    public DirectionType Direction { get; set; }
    /// <summary>
    /// 持仓量
    /// </summary>
    public int TotalAmt { get; set; }
    /// <summary>
    /// 投资者保证金
    /// </summary>
    public double Margin { get; set; }
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin { get; set; }
    /// <summary>
    /// 保证金率
    /// </summary>
    public double MarginRateByMoney { get; set; }
    /// <summary>
    /// 保证金率(按手数)
    /// </summary>
    public double MarginRateByVolume { get; set; }
    /// <summary>
    /// 单腿编号
    /// </summary>
    public int LegId { get; set; }
    /// <summary>
    /// 单腿乘数
    /// </summary>
    public int LegMultiple { get; set; }
    /// <summary>
    /// 成交组号
    /// </summary>
    public int TradeGroupId { get; set; }
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 组合持仓合约编码
    /// </summary>
    public string CombInstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 构造函数
    /// </summary>
    public InvestorPositionCombineDetailField() { }
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="investorPositionCombineDetail"></param>
    public InvestorPositionCombineDetailField(TradeVersion tradeVersion, CThostFtdcInvestorPositionCombineDetailField investorPositionCombineDetail)
    {
        TradingDay = investorPositionCombineDetail.TradingDay;
        OpenDate = investorPositionCombineDetail.OpenDate;
        ExchangeId = investorPositionCombineDetail.ExchangeId;
        SettlementId = investorPositionCombineDetail.SettlementId;
        BrokerId = investorPositionCombineDetail.BrokerId;
        InvestorId = investorPositionCombineDetail.InvestorId;
        ComTradeId = investorPositionCombineDetail.ComTradeId;
        TradeId = investorPositionCombineDetail.TradeId;
        HedgeFlag = investorPositionCombineDetail.HedgeFlag;
        Direction = investorPositionCombineDetail.Direction;
        TotalAmt = investorPositionCombineDetail.TotalAmt;
        Margin = investorPositionCombineDetail.Margin;
        ExchMargin = investorPositionCombineDetail.ExchMargin;
        MarginRateByMoney = investorPositionCombineDetail.MarginRateByMoney;
        MarginRateByVolume = investorPositionCombineDetail.MarginRateByVolume;
        LegId = investorPositionCombineDetail.LegId;
        LegMultiple = investorPositionCombineDetail.LegMultiple;
        TradeGroupId = investorPositionCombineDetail.TradeGroupId;
        InvestUnitId = investorPositionCombineDetail.InvestUnitId;
        InstrumentId = tradeVersion.PropertySelected(investorPositionCombineDetail.Reserve1, investorPositionCombineDetail.InstrumentId);
        CombInstrumentId = tradeVersion.PropertySelected(investorPositionCombineDetail.Reserve2, investorPositionCombineDetail.CombInstrumentId);
    }
}
