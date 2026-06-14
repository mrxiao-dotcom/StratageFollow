using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 期权交易成本查询
/// </summary>
public class QryOptionInstrTradeCostField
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
    /// 期权合约报价
    /// </summary>
    public double InputPrice { get; set; }
    /// <summary>
    /// 标的价格,填0则用昨结算价
    /// </summary>
    public double UnderlyingPrice { get; set; }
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
    /// 将当前对象转换为对应的CTP结构体
    /// </summary>
    /// <returns>转换后的CTP结构体</returns>
    public CThostFtdcQryOptionInstrTradeCostField GetMapField()
    {
        return new CThostFtdcQryOptionInstrTradeCostField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            HedgeFlag = HedgeFlag,
            InputPrice = InputPrice,
            UnderlyingPrice = UnderlyingPrice,
            ExchangeId = ExchangeId,
            InvestUnitId = InvestUnitId,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId
        };
    }
}
