using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 合约状态
/// </summary>
public class InstrumentStatusField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 结算组代码
    /// </summary>
    public string SettlementGroupId { get; set; } = string.Empty;
    /// <summary>
    /// 合约交易状态
    /// </summary>
    public InstrumentStatusType InstrumentStatus { get; set; }
    /// <summary>
    /// 交易阶段编号
    /// </summary>
    public int TradingSegmentSN { get; set; }
    /// <summary>
    /// 进入本状态时间
    /// </summary>
    public string EnterTime { get; set; } = string.Empty;
    /// <summary>
    /// 进入本状态原因
    /// </summary>
    public InstStatusEnterReasonType EnterReason { get; set; }
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public InstrumentStatusField()
    {

    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="instrumentStatus"></param>
    public InstrumentStatusField(TradeVersion tradeVersion, CThostFtdcInstrumentStatusField instrumentStatus)
    {
        ExchangeId = instrumentStatus.ExchangeId;
        SettlementGroupId = instrumentStatus.SettlementGroupId;
        InstrumentStatus = instrumentStatus.InstrumentStatus;
        TradingSegmentSN = instrumentStatus.TradingSegmentSN;
        EnterTime = instrumentStatus.EnterTime;
        EnterReason = instrumentStatus.EnterReason;
        ExchangeInstId = tradeVersion.PropertySelected(instrumentStatus.Reserve1, instrumentStatus.ExchangeInstId);
        InstrumentId = tradeVersion.PropertySelected(instrumentStatus.Reserve2, instrumentStatus.InstrumentId);
    }
}
