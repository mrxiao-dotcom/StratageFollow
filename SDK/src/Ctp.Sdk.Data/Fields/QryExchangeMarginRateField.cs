using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询交易所保证金率
/// </summary>
public class QryExchangeMarginRateField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryExchangeMarginRateField GetMapField()
    {
        return new CThostFtdcQryExchangeMarginRateField
        {
            BrokerId = BrokerId,
            HedgeFlag = HedgeFlag,
            ExchangeId = ExchangeId,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId
        };
    }
}
