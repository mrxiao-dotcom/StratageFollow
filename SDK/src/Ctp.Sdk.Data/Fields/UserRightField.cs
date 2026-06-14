using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户权限
/// </summary>
public class UserRightField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 客户权限类型
    /// </summary>
    public UserRightTypeType UserRightType { get; set; }
    /// <summary>
    /// 是否禁止
    /// </summary>
    public int IsForbidden { get; set; }
}
