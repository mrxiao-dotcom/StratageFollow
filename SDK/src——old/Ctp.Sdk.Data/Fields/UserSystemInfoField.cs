namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户系统信息
/// </summary>
public class UserSystemInfoField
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
    /// 用户端系统内部信息长度
    /// </summary>
    public int ClientSystemInfoLen { get; set; }
    /// <summary>
    /// 用户端系统内部信息
    /// </summary>
    public string ClientSystemInfo { get; set; } = string.Empty;
    /// <summary>
    /// 终端IP端口
    /// </summary>
    public int ClientIPPort { get; set; }
    /// <summary>
    /// 登录成功时间
    /// </summary>
    public string ClientLoginTime { get; set; } = string.Empty;
    /// <summary>
    /// App代码
    /// </summary>
    public string ClientAppId { get; set; } = string.Empty;
    /// <summary>
    /// 用户公网IP
    /// </summary>
    public string ClientPublicIP { get; set; } = string.Empty;
    /// <summary>
    /// 客户登录备注2
    /// </summary>
    public string ClientLoginRemark { get; set; } = string.Empty;
}
