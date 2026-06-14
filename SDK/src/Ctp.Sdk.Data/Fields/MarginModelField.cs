namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者保证金率模板
/// </summary>
public class MarginModelField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 保证金率模板代码
    /// </summary>
    public string MarginModelId { get; set; } = string.Empty;
    /// <summary>
    /// 模板名称
    /// </summary>
    public string MarginModelName { get; set; } = string.Empty;
}
