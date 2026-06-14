using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易所保证金率调整
/// </summary>
public class ExchangeMarginRateAdjustField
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
    /// 跟随交易所投资者多头保证金率
    /// </summary>
    public double LongMarginRatioByMoney { get; set; }
    /// <summary>
    /// 跟随交易所投资者多头保证金费
    /// </summary>
    public double LongMarginRatioByVolume { get; set; }
    /// <summary>
    /// 跟随交易所投资者空头保证金率
    /// </summary>
    public double ShortMarginRatioByMoney { get; set; }
    /// <summary>
    /// 跟随交易所投资者空头保证金费
    /// </summary>
    public double ShortMarginRatioByVolume { get; set; }
    /// <summary>
    /// 交易所多头保证金率
    /// </summary>
    public double ExchLongMarginRatioByMoney { get; set; }
    /// <summary>
    /// 交易所多头保证金费
    /// </summary>
    public double ExchLongMarginRatioByVolume { get; set; }
    /// <summary>
    /// 交易所空头保证金率
    /// </summary>
    public double ExchShortMarginRatioByMoney { get; set; }
    /// <summary>
    /// 交易所空头保证金费
    /// </summary>
    public double ExchShortMarginRatioByVolume { get; set; }
    /// <summary>
    /// 不跟随交易所投资者多头保证金率
    /// </summary>
    public double NoLongMarginRatioByMoney { get; set; }
    /// <summary>
    /// 不跟随交易所投资者多头保证金费
    /// </summary>
    public double NoLongMarginRatioByVolume { get; set; }
    /// <summary>
    /// 不跟随交易所投资者空头保证金率
    /// </summary>
    public double NoShortMarginRatioByMoney { get; set; }
    /// <summary>
    /// 不跟随交易所投资者空头保证金费
    /// </summary>
    public double NoShortMarginRatioByVolume { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public ExchangeMarginRateAdjustField()
    {
    }

    /// <summary>
    /// 构造函数 
    /// </summary>
    /// <param name="field"></param>
    /// <param name="tradeVersion"></param>
    public ExchangeMarginRateAdjustField(TradeVersion tradeVersion, CThostFtdcExchangeMarginRateAdjustField field)
    {
        BrokerId = field.BrokerId;
        HedgeFlag = field.HedgeFlag;
        LongMarginRatioByMoney = field.LongMarginRatioByMoney;
        LongMarginRatioByVolume = field.LongMarginRatioByVolume;
        ShortMarginRatioByMoney = field.ShortMarginRatioByMoney;
        ShortMarginRatioByVolume = field.ShortMarginRatioByVolume;
        ExchLongMarginRatioByMoney = field.ExchLongMarginRatioByMoney;
        ExchLongMarginRatioByVolume = field.ExchLongMarginRatioByVolume;
        ExchShortMarginRatioByMoney = field.ExchShortMarginRatioByMoney;
        ExchShortMarginRatioByVolume = field.ExchShortMarginRatioByVolume;
        NoLongMarginRatioByMoney = field.NoLongMarginRatioByMoney;
        NoLongMarginRatioByVolume = field.NoLongMarginRatioByVolume;
        NoShortMarginRatioByMoney = field.NoShortMarginRatioByMoney;
        NoShortMarginRatioByVolume = field.NoShortMarginRatioByVolume;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
    }
}
