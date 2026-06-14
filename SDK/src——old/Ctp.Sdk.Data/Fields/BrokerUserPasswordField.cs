namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 经纪公司用户口令
/// </summary>
public class BrokerUserPasswordField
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
    /// 密码
    /// </summary>
    public string Password { get; set; } = string.Empty;
    /// <summary>
    /// 上次修改时间
    /// </summary>
    public string LastUpdateTime { get; set; } = string.Empty;
    /// <summary>
    /// 上次登陆时间
    /// </summary>
    public string LastLoginTime { get; set; } = string.Empty;
    /// <summary>
    /// 密码过期时间
    /// </summary>
    public string ExpireDate { get; set; } = string.Empty;
    /// <summary>
    /// 弱密码过期时间
    /// </summary>
    public string WeakExpireDate { get; set; } = string.Empty;
}
