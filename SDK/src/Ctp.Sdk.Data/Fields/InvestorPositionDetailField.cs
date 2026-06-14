using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者持仓明细
/// </summary>
public class InvestorPositionDetailField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 买卖
    /// </summary>
    public DirectionType Direction { get; set; }
    /// <summary>
    /// 开仓日期
    /// </summary>
    public string OpenDate { get; set; } = string.Empty;
    /// <summary>
    /// 成交编号
    /// </summary>
    public string TradeId { get; set; } = string.Empty;
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 开仓价
    /// </summary>
    public double OpenPrice { get; set; }
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 成交类型
    /// </summary>
    public TradeTypeType TradeType { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 逐日盯市平仓盈亏
    /// </summary>
    public double CloseProfitByDate { get; set; }
    /// <summary>
    /// 逐笔对冲平仓盈亏
    /// </summary>
    public double CloseProfitByTrade { get; set; }
    /// <summary>
    /// 逐日盯市持仓盈亏
    /// </summary>
    public double PositionProfitByDate { get; set; }
    /// <summary>
    /// 逐笔对冲持仓盈亏
    /// </summary>
    public double PositionProfitByTrade { get; set; }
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
    /// 昨结算价
    /// </summary>
    public double LastSettlementPrice { get; set; }
    /// <summary>
    /// 结算价
    /// </summary>
    public double SettlementPrice { get; set; }
    /// <summary>
    /// 平仓量
    /// </summary>
    public int CloseVolume { get; set; }
    /// <summary>
    /// 平仓金额
    /// </summary>
    public double CloseAmount { get; set; }
    /// <summary>
    /// 先开先平剩余数量（DCE）
    /// </summary>
    public int TimeFirstVolume { get; set; }
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 特殊持仓标志
    /// </summary>
    public SpecPosiTypeType SpecPosiType { get; set; }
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
    public InvestorPositionDetailField() { }

    /// <summary>
    /// 构造函数，转换补全数据
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="investorPositionDetail">投资者持仓明细信息</param>
    public InvestorPositionDetailField(TradeVersion tradeVersion, CThostFtdcInvestorPositionDetailField investorPositionDetail)
    {
        BrokerId = investorPositionDetail.BrokerId;
        InvestorId = investorPositionDetail.InvestorId;
        HedgeFlag = investorPositionDetail.HedgeFlag;
        Direction = investorPositionDetail.Direction;
        OpenDate = investorPositionDetail.OpenDate;
        TradeId = investorPositionDetail.TradeId;
        Volume = investorPositionDetail.Volume;
        OpenPrice = investorPositionDetail.OpenPrice;
        TradingDay = investorPositionDetail.TradingDay;
        SettlementId = investorPositionDetail.SettlementId;
        TradeType = investorPositionDetail.TradeType;
        ExchangeId = investorPositionDetail.ExchangeId;
        CloseProfitByDate = investorPositionDetail.CloseProfitByDate;
        CloseProfitByTrade = investorPositionDetail.CloseProfitByTrade;
        PositionProfitByDate = investorPositionDetail.PositionProfitByDate;
        PositionProfitByTrade = investorPositionDetail.PositionProfitByTrade;
        Margin = investorPositionDetail.Margin;
        ExchMargin = investorPositionDetail.ExchMargin;
        MarginRateByMoney = investorPositionDetail.MarginRateByMoney;
        MarginRateByVolume = investorPositionDetail.MarginRateByVolume;
        LastSettlementPrice = investorPositionDetail.LastSettlementPrice;
        SettlementPrice = investorPositionDetail.SettlementPrice;
        CloseVolume = investorPositionDetail.CloseVolume;
        CloseAmount = investorPositionDetail.CloseAmount;
        TimeFirstVolume = investorPositionDetail.TimeFirstVolume;
        InvestUnitId = investorPositionDetail.InvestUnitId;
        SpecPosiType = investorPositionDetail.SpecPosiType;
        InstrumentId = tradeVersion.PropertySelected(investorPositionDetail.Reserve1, investorPositionDetail.InstrumentId);
        CombInstrumentId = tradeVersion.PropertySelected(investorPositionDetail.Reserve2, investorPositionDetail.CombInstrumentId);
    }
}
