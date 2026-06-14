using Ctp.Sdk.Data.Enums;

namespace Trade.Client.Core.Settings;

/// <summary>
/// 客户端的配置
/// </summary>
public class ClientSetting
{
    /// <summary>
    /// 交易前置地址
    /// </summary>
    public string FrontAddress { get; set; } = string.Empty;
    /// <summary>
    /// BrokerId
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户名
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; } = string.Empty;
    /// <summary>
    /// 认证码
    /// </summary>
    public string AuthCode { get; set; } = string.Empty;
    /// <summary>
    /// AppId
    /// </summary>
    public string AppId { get; set; } = string.Empty;
    /// <summary>
    /// 用户端产品信息
    /// </summary>
    public string UserProductInfo { get; set; } = string.Empty;
    /// <summary>
    /// 是否忽略认证
    /// </summary>
    public bool IgnoreAuth { get; set; }
    /// <summary>
    /// Ctp的版本
    /// </summary>
    public TradeVersion TradeVersion { get; set; }
}
