namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 结算引用
/// </summary>
public class SettlementRefField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
}
