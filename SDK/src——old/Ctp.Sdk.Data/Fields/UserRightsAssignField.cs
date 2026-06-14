namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 灾备中心交易权限
/// </summary>
public class UserRightsAssignField
{
    /// <summary>
    /// 应用单元代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 交易中心代码
    /// </summary>
    public int DRIdentityId { get; set; }
}
