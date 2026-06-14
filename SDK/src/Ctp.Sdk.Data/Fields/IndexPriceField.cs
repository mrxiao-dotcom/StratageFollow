namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 股指现货指数
/// </summary>
public class IndexPriceField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 指数现货收盘价
    /// </summary>
    public double ClosePrice { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
