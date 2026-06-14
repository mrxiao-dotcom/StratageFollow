using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 当前报单手续费的详细内容
/// </summary>
public class InstrumentOrderCommRateField
{
    /// <summary>
    /// 投资者范围
    /// </summary>
    public InvestorRangeType InvestorRange { get; set; }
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
    /// 报单手续费
    /// </summary>
    public double OrderCommByVolume { get; set; }
    /// <summary>
    /// 撤单手续费
    /// </summary>
    public double OrderActionCommByVolume { get; set; }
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
    /// 初始化报单手续费的详细内容
    /// </summary>
    public InstrumentOrderCommRateField()
    {
    }

    /// <summary>
    /// 从CTP结构体初始化报单手续费的详细内容
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CTP结构体</param>
    public InstrumentOrderCommRateField(TradeVersion tradeVersion, CThostFtdcInstrumentOrderCommRateField field)
    {
        InvestorRange = field.InvestorRange;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        HedgeFlag = field.HedgeFlag;
        OrderCommByVolume = field.OrderCommByVolume;
        OrderActionCommByVolume = field.OrderActionCommByVolume;
        ExchangeId = field.ExchangeId;
        InvestUnitId = field.InvestUnitId;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
    }
}
