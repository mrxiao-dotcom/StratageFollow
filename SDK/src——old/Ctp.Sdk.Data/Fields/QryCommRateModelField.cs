namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 请求查询投资者手续费率模板
/// </summary>
public class QryCommRateModelField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 手续费率模板代码
    /// </summary>
    public string CommModelId { get; set; } = string.Empty;
}
