using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 经纪公司用户
/// </summary>
public class BrokerUserField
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
    /// 用户名称
    /// </summary>
    public string UserName { get; set; } = string.Empty;
    /// <summary>
    /// 用户类型
    /// </summary>
    public UserTypeType UserType { get; set; }
    /// <summary>
    /// 是否活跃
    /// </summary>
    public int IsActive { get; set; }
    /// <summary>
    /// 是否使用令牌
    /// </summary>
    public int IsUsingOTP { get; set; }
    /// <summary>
    /// 是否强制终端认证
    /// </summary>
    public int IsAuthForce { get; set; }
}
