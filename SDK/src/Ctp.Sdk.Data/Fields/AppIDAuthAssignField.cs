namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// App客户端权限分配
/// </summary>
public class AppIdAuthAssignField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// App代码
    /// </summary>
    public string AppId { get; set; } = string.Empty;
    /// <summary>
    /// 交易中心代码
    /// </summary>
    public int DRIdentityId { get; set; }
}
