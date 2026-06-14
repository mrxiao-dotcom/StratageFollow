using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易所保证金率
/// </summary>
public class ExchangeMarginRateField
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
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public ExchangeMarginRateField() { }
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="exchangeMarginRate">交易所保证金率</param>
    public ExchangeMarginRateField(TradeVersion tradeVersion, CThostFtdcExchangeMarginRateField exchangeMarginRate)
    {
        BrokerId = exchangeMarginRate.BrokerId;
        HedgeFlag = exchangeMarginRate.HedgeFlag;
        LongMarginRatioByMoney = exchangeMarginRate.LongMarginRatioByMoney;
        LongMarginRatioByVolume = exchangeMarginRate.LongMarginRatioByVolume;
        ShortMarginRatioByMoney = exchangeMarginRate.ShortMarginRatioByMoney;
        ShortMarginRatioByVolume = exchangeMarginRate.ShortMarginRatioByVolume;
        ExchangeId = exchangeMarginRate.ExchangeId;
        InstrumentId = tradeVersion.PropertySelected(exchangeMarginRate.Reserve1, exchangeMarginRate.InstrumentId);
    }
}
