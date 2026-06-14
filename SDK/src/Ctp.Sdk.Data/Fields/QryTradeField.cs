using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询成交
/// </summary>
public class QryTradeField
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
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 成交编号
    /// </summary>
    public string TradeId { get; set; } = string.Empty;
    /// <summary>
    /// 开始时间
    /// </summary>
    public string TradeTimeStart { get; set; } = string.Empty;
    /// <summary>
    /// 结束时间
    /// </summary>
    public string TradeTimeEnd { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryTradeField GetMapField()
    {
        return new CThostFtdcQryTradeField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ExchangeId = ExchangeId,
            TradeId = TradeId,
            TradeTimeStart = TradeTimeStart,
            TradeTimeEnd = TradeTimeEnd,
            InvestUnitId = InvestUnitId,
            InstrumentId = InstrumentId
        };
    }
}
