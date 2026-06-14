using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 询价查询
/// </summary>
public class QryForQuoteField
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
    /// 开始时间
    /// </summary>
    public string InsertTimeStart { get; set; } = string.Empty;
    /// <summary>
    /// 结束时间
    /// </summary>
    public string InsertTimeEnd { get; set; } = string.Empty;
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
    public CThostFtdcQryForQuoteField GetMapField()
    {
        return new CThostFtdcQryForQuoteField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ExchangeId = ExchangeId,
            InsertTimeStart = InsertTimeStart,
            InsertTimeEnd = InsertTimeEnd,
            InvestUnitId = InvestUnitId,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId
        };
    }
}
