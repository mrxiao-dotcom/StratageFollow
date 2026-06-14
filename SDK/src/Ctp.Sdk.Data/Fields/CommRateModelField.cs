namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者手续费率模板
/// </summary>
public class CommRateModelField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 手续费率模板代码
    /// </summary>
    public string CommModelId { get; set; } = string.Empty;
    /// <summary>
    /// 模板名称
    /// </summary>
    public string CommModelName { get; set; } = string.Empty;
}
