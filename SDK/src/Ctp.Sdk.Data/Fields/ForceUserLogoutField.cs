namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 强制交易员退出
/// </summary>
public class ForceUserLogoutField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
}
