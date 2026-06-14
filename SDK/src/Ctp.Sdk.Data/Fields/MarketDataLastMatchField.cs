namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 行情最新成交属性
/// </summary>
public class MarketDataLastMatchField
{
    /// <summary>
    /// 最新价
    /// </summary>
    public double LastPrice { get; set; }
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 成交金额
    /// </summary>
    public double Turnover { get; set; }
    /// <summary>
    /// 持仓量
    /// </summary>
    public double OpenInterest { get; set; }
}
