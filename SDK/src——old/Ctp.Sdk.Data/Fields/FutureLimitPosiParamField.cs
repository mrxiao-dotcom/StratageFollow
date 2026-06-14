using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 期货持仓限制参数
/// </summary>
public class FutureLimitPosiParamField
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
    /// 当日投机开仓数量限制
    /// </summary>
    public int SpecOpenVolume { get; set; }
    /// <summary>
    /// 当日套利开仓数量限制
    /// </summary>
    public int ArbiOpenVolume { get; set; }
    /// <summary>
    /// 当日投机+套利开仓数量限制
    /// </summary>
    public int OpenVolume { get; set; }
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
}
