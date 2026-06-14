using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 合约保证金率
/// </summary>
public class InstrumentMarginRateField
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
    /// 多头保证金率
    /// </summary>
    public double LongMarginRatioByMoney { get; set; }
    /// <summary>
    /// 多头保证金费
    /// </summary>
    public double LongMarginRatioByVolume { get; set; }
    /// <summary>
    /// 空头保证金率
    /// </summary>
    public double ShortMarginRatioByMoney { get; set; }
    /// <summary>
    /// 空头保证金费
    /// </summary>
    public double ShortMarginRatioByVolume { get; set; }
    /// <summary>
    /// 是否相对交易所收取
    /// </summary>
    public int IsRelative { get; set; }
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
    /// 构造函数
    /// </summary>
    public InstrumentMarginRateField() { }

    /// <summary>
    /// 构造函数, 转换补全数据
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="instrumentMarginRate"></param>

    public InstrumentMarginRateField(TradeVersion tradeVersion, CThostFtdcInstrumentMarginRateField instrumentMarginRate)
    {
        InvestorRange = instrumentMarginRate.InvestorRange;
        BrokerId = instrumentMarginRate.BrokerId;
        InvestorId = instrumentMarginRate.InvestorId;
        HedgeFlag = instrumentMarginRate.HedgeFlag;
        LongMarginRatioByMoney = instrumentMarginRate.LongMarginRatioByMoney;
        LongMarginRatioByVolume = instrumentMarginRate.LongMarginRatioByVolume;
        ShortMarginRatioByMoney = instrumentMarginRate.ShortMarginRatioByMoney;
        ShortMarginRatioByVolume = instrumentMarginRate.ShortMarginRatioByVolume;
        IsRelative = instrumentMarginRate.IsRelative;
        ExchangeId = instrumentMarginRate.ExchangeId;
        InvestUnitId = instrumentMarginRate.InvestUnitId;
        InstrumentId = tradeVersion.PropertySelected(instrumentMarginRate.Reserve1, instrumentMarginRate.InstrumentId);
    }
}
