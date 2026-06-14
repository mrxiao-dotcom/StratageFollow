using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易所成交
/// </summary>
public class ExchangeTradeField
{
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
    /// 成交来源
    /// </summary>
    public TradeSourceType TradeSource { get; set; }
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
}
