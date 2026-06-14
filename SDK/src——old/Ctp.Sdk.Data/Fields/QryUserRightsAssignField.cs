namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询用户下单权限分配表
/// </summary>
public class QryUserRightsAssignField
{
    /// <summary>
    /// 应用单元代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
}
