namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 行情最优价属性
/// </summary>
public class MarketDataBestPriceField
{
    /// <summary>
    /// 申买价一
    /// </summary>
    public double BidPrice1 { get; set; }
    /// <summary>
    /// 申买量一
    /// </summary>
    public int BidVolume1 { get; set; }
    /// <summary>
    /// 申卖价一
    /// </summary>
    public double AskPrice1 { get; set; }
    /// <summary>
    /// 申卖量一
    /// </summary>
    public int AskVolume1 { get; set; }
}
