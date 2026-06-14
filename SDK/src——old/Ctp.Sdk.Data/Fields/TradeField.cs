using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 成交
/// </summary>
public class TradeField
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
    /// 报单引用
    /// </summary>
    public string OrderRef { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 成交编号
    /// </summary>
    public string TradeId { get; set; } = string.Empty;
    /// <summary>
    /// 买卖方向
    /// </summary>
    public DirectionType Direction { get; set; }
    /// <summary>
    /// 报单编号
    /// </summary>
    public string OrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 会员代码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 客户代码
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
    /// <summary>
    /// 交易角色
    /// </summary>
    public TradingRoleType TradingRole { get; set; }
    /// <summary>
    /// 开平标志
    /// </summary>
    public OffsetFlagType OffsetFlag { get; set; }
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 价格
    /// </summary>
    public double Price { get; set; }
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 成交时期
    /// </summary>
    public string TradeDate { get; set; } = string.Empty;
    /// <summary>
    /// 成交时间
    /// </summary>
    public string TradeTime { get; set; } = string.Empty;
    /// <summary>
    /// 成交类型
    /// </summary>
    public TradeTypeType TradeType { get; set; }
    /// <summary>
    /// 成交价来源
    /// </summary>
    public PriceSourceType PriceSource { get; set; }
    /// <summary>
    /// 交易所交易员代码
    /// </summary>
    public string TraderId { get; set; } = string.Empty;
    /// <summary>
    /// 本地报单编号
    /// </summary>
    public string OrderLocalId { get; set; } = string.Empty;
    /// <summary>
    /// 结算会员编号
    /// </summary>
    public string ClearingPartId { get; set; } = string.Empty;
    /// <summary>
    /// 业务单元
    /// </summary>
    public string BusinessUnit { get; set; } = string.Empty;
    /// <summary>
    /// 序号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 经纪公司报单编号
    /// </summary>
    public int BrokerOrderSeq { get; set; }
    /// <summary>
    /// 成交来源
    /// </summary>
    public TradeSourceType TradeSource { get; set; }
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public TradeField() { }

    /// <summary>
    /// 构造函数, 转换补全数据
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="trade">成交数据</param>
    public TradeField(TradeVersion tradeVersion, CThostFtdcTradeField trade)
    {
        BrokerId = trade.BrokerId;
        InvestorId = trade.InvestorId;
        OrderRef = trade.OrderRef;
        UserId = trade.UserId;
        ExchangeId = trade.ExchangeId;
        TradeId = trade.TradeId;
        Direction = trade.Direction;
        OrderSysId = trade.OrderSysId;
        ParticipantId = trade.ParticipantId;
        ClientId = trade.ClientId;
        TradingRole = trade.TradingRole;
        OffsetFlag = trade.OffsetFlag;
        HedgeFlag = trade.HedgeFlag;
        Price = trade.Price;
        Volume = trade.Volume;
        TradeDate = trade.TradeDate;
        TradeTime = trade.TradeTime;
        TradeType = trade.TradeType;
        PriceSource = trade.PriceSource;
        TraderId = trade.TraderId;
        OrderLocalId = trade.OrderLocalId;
        ClearingPartId = trade.ClearingPartId;
        BusinessUnit = trade.BusinessUnit;
        SequenceNo = trade.SequenceNo;
        TradingDay = trade.TradingDay;
        SettlementId = trade.SettlementId;
        BrokerOrderSeq = trade.BrokerOrderSeq;
        TradeSource = trade.TradeSource;
        InvestUnitId = trade.InvestUnitId;
        InstrumentId = tradeVersion.PropertySelected(trade.Reserve1, trade.InstrumentId);
        ExchangeInstId = tradeVersion.PropertySelected(trade.Reserve2, trade.ExchangeInstId);
    }
}
