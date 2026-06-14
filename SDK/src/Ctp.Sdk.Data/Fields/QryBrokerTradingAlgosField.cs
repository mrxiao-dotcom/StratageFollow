using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询经纪公司交易算法
/// </summary>
public class QryBrokerTradingAlgosField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>查询经纪公司交易算法结构体</returns>
    public CThostFtdcQryBrokerTradingAlgosField GetMapField()
    {
        return new CThostFtdcQryBrokerTradingAlgosField
        {
            BrokerId = BrokerId,
            ExchangeId = ExchangeId,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId
        };
    }
}
