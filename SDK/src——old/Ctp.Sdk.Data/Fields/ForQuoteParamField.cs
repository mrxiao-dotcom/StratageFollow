namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 询价价差参数
/// </summary>
public class ForQuoteParamField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 最新价
    /// </summary>
    public double LastPrice { get; set; }
    /// <summary>
    /// 价差
    /// </summary>
    public double PriceInterval { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
