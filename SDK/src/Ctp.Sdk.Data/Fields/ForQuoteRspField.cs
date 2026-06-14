namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 发给做市商的询价请求
/// </summary>
public class ForQuoteRspField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 询价编号
    /// </summary>
    public string ForQuoteSysId { get; set; } = string.Empty;
    /// <summary>
    /// 询价时间
    /// </summary>
    public string ForQuoteTime { get; set; } = string.Empty;
    /// <summary>
    /// 业务日期
    /// </summary>
    public string ActionDay { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
