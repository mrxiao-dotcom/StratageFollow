namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 行情基础属性
/// </summary>
public class MarketDataBaseField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 上次结算价
    /// </summary>
    public double PreSettlementPrice { get; set; }
    /// <summary>
    /// 昨收盘
    /// </summary>
    public double PreClosePrice { get; set; }
    /// <summary>
    /// 昨持仓量
    /// </summary>
    public double PreOpenInterest { get; set; }
    /// <summary>
    /// 昨虚实度
    /// </summary>
    public double PreDelta { get; set; }
}
