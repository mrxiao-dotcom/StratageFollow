using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询交易所调整保证金率
/// </summary>
public class QryExchangeMarginRateAdjustField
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
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryExchangeMarginRateAdjustField GetMapField()
    {
        return new CThostFtdcQryExchangeMarginRateAdjustField
        {
            BrokerId = BrokerId,
            HedgeFlag = HedgeFlag,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId
        };
    }
}
