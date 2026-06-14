using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 当前期权合约最小保证金
/// </summary>
public class OptionInstrMiniMarginField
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
    /// 单位（手）期权合约最小保证金
    /// </summary>
    public double MinMargin { get; set; }
    /// <summary>
    /// 取值方式
    /// </summary>
    public ValueMethodType ValueMethod { get; set; }
    /// <summary>
    /// 是否跟随交易所收取
    /// </summary>
    public int IsRelative { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
