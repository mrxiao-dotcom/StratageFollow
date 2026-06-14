namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 登录信息
/// </summary>
public class LogoutAllField
{
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 系统名称
    /// </summary>
    public string SystemName { get; set; } = string.Empty;
}
