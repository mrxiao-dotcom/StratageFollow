namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 请求查询投资者保证金率模板
/// </summary>
public class QryMarginModelField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 保证金率模板代码
    /// </summary>
    public string MarginModelId { get; set; } = string.Empty;
}
