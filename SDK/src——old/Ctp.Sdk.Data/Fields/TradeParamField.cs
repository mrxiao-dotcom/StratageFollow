using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易参数
/// </summary>
public class TradeParamField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 参数代码
    /// </summary>
    public TradeParamIdType TradeParamId { get; set; }
    /// <summary>
    /// 参数代码值
    /// </summary>
    public string TradeParamValue { get; set; } = string.Empty;
    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; } = string.Empty;
}
