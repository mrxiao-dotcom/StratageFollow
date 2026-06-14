namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 禁止登录IP
/// </summary>
public class LoginForbiddenIPField
{
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
}
