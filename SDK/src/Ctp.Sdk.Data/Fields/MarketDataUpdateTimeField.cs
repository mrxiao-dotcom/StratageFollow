namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 行情更新时间属性
/// </summary>
public class MarketDataUpdateTimeField
{
    /// <summary>
    /// 最后修改时间
    /// </summary>
    public string UpdateTime { get; set; } = string.Empty;
    /// <summary>
    /// 最后修改毫秒
    /// </summary>
    public int UpdateMillisec { get; set; }
    /// <summary>
    /// 业务日期
    /// </summary>
    public string ActionDay { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
