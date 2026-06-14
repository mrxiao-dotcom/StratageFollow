namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 行情静态属性
/// </summary>
public class MarketDataStaticField
{
    /// <summary>
    /// 今开盘
    /// </summary>
    public double OpenPrice { get; set; }
    /// <summary>
    /// 最高价
    /// </summary>
    public double HighestPrice { get; set; }
    /// <summary>
    /// 最低价
    /// </summary>
    public double LowestPrice { get; set; }
    /// <summary>
    /// 今收盘
    /// </summary>
    public double ClosePrice { get; set; }
    /// <summary>
    /// 涨停板价
    /// </summary>
    public double UpperLimitPrice { get; set; }
    /// <summary>
    /// 跌停板价
    /// </summary>
    public double LowerLimitPrice { get; set; }
    /// <summary>
    /// 本次结算价
    /// </summary>
    public double SettlementPrice { get; set; }
    /// <summary>
    /// 今虚实度
    /// </summary>
    public double CurrDelta { get; set; }
}
