using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 浮动盈亏算法
/// </summary>
public class PositionProfitAlgorithmField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 盈亏算法
    /// </summary>
    public AlgorithmType Algorithm { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
}
