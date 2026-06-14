using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 当前期权合约手续费的详细内容
/// </summary>
public class OptionInstrCommRateField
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
    /// 开仓手续费率
    /// </summary>
    public double OpenRatioByMoney { get; set; }
    /// <summary>
    /// 开仓手续费
    /// </summary>
    public double OpenRatioByVolume { get; set; }
    /// <summary>
    /// 平仓手续费率
    /// </summary>
    public double CloseRatioByMoney { get; set; }
    /// <summary>
    /// 平仓手续费
    /// </summary>
    public double CloseRatioByVolume { get; set; }
    /// <summary>
    /// 平今手续费率
    /// </summary>
    public double CloseTodayRatioByMoney { get; set; }
    /// <summary>
    /// 平今手续费
    /// </summary>
    public double CloseTodayRatioByVolume { get; set; }
    /// <summary>
    /// 执行手续费率
    /// </summary>
    public double StrikeRatioByMoney { get; set; }
    /// <summary>
    /// 执行手续费
    /// </summary>
    public double StrikeRatioByVolume { get; set; }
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
    /// 默认构造函数
    /// </summary>
    public OptionInstrCommRateField()
    {
    }

    /// <summary>
    /// 从CThostFtdcOptionInstrCommRateField创建OptionInstrCommRateField
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CThostFtdcOptionInstrCommRateField</param>
    public OptionInstrCommRateField(TradeVersion tradeVersion, CThostFtdcOptionInstrCommRateField field)
    {
        InvestorRange = (InvestorRangeType)field.InvestorRange;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        OpenRatioByMoney = field.OpenRatioByMoney;
        OpenRatioByVolume = field.OpenRatioByVolume;
        CloseRatioByMoney = field.CloseRatioByMoney;
        CloseRatioByVolume = field.CloseRatioByVolume;
        CloseTodayRatioByMoney = field.CloseTodayRatioByMoney;
        CloseTodayRatioByVolume = field.CloseTodayRatioByVolume;
        StrikeRatioByMoney = field.StrikeRatioByMoney;
        StrikeRatioByVolume = field.StrikeRatioByVolume;
        ExchangeId = field.ExchangeId;
        InvestUnitId = field.InvestUnitId;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
    }
}
