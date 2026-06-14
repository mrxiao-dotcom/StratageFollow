using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 正在同步中的合约保证金率
/// </summary>
public class SyncingInstrumentMarginRateField
{
    /// <summary>
    /// 投资者范围
    /// </summary>
    public InvestorRangeType InvestorRange { get; set; }
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 多头保证金率
    /// </summary>
    public double LongMarginRatioByMoney { get; set; }
    /// <summary>
    /// 多头保证金费
    /// </summary>
    public double LongMarginRatioByVolume { get; set; }
    /// <summary>
    /// 空头保证金率
    /// </summary>
    public double ShortMarginRatioByMoney { get; set; }
    /// <summary>
    /// 空头保证金费
    /// </summary>
    public double ShortMarginRatioByVolume { get; set; }
    /// <summary>
    /// 是否相对交易所收取
    /// </summary>
    public int IsRelative { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
