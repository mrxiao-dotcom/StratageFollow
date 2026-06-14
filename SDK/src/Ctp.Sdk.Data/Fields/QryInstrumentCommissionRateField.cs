using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询手续费率
/// </summary>
public class QryInstrumentCommissionRateField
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
    public CThostFtdcQryInstrumentCommissionRateField GetMapField()
    {
        return new CThostFtdcQryInstrumentCommissionRateField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ExchangeId = ExchangeId,
            InvestUnitId = InvestUnitId,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId
        };
    }
}
