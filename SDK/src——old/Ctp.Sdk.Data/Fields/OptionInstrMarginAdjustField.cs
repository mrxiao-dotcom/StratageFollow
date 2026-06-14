using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 当前期权合约保证金调整系数
/// </summary>
public class OptionInstrMarginAdjustField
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
    /// 投机空头保证金调整系数
    /// </summary>
    public double SShortMarginRatioByMoney { get; set; }
    /// <summary>
    /// 投机空头保证金调整系数
    /// </summary>
    public double SShortMarginRatioByVolume { get; set; }
    /// <summary>
    /// 保值空头保证金调整系数
    /// </summary>
    public double HShortMarginRatioByMoney { get; set; }
    /// <summary>
    /// 保值空头保证金调整系数
    /// </summary>
    public double HShortMarginRatioByVolume { get; set; }
    /// <summary>
    /// 套利空头保证金调整系数
    /// </summary>
    public double AShortMarginRatioByMoney { get; set; }
    /// <summary>
    /// 套利空头保证金调整系数
    /// </summary>
    public double AShortMarginRatioByVolume { get; set; }
    /// <summary>
    /// 是否跟随交易所收取
    /// </summary>
    public int IsRelative { get; set; }
    /// <summary>
    /// 做市商空头保证金调整系数
    /// </summary>
    public double MShortMarginRatioByMoney { get; set; }
    /// <summary>
    /// 做市商空头保证金调整系数
    /// </summary>
    public double MShortMarginRatioByVolume { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
