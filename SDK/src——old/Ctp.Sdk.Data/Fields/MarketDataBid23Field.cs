namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 行情申买二、三属性
/// </summary>
public class MarketDataBid23Field
{
    /// <summary>
    /// 申买价二
    /// </summary>
    public double BidPrice2 { get; set; }
    /// <summary>
    /// 申买量二
    /// </summary>
    public int BidVolume2 { get; set; }
    /// <summary>
    /// 申买价三
    /// </summary>
    public double BidPrice3 { get; set; }
    /// <summary>
    /// 申买量三
    /// </summary>
    public int BidVolume3 { get; set; }
}
