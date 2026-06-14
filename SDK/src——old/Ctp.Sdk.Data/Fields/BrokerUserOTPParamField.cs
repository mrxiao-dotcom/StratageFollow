using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户动态令牌参数
/// </summary>
public class BrokerUserOTPParamField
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
    /// 动态令牌提供商
    /// </summary>
    public string OTPVendorsId { get; set; } = string.Empty;
    /// <summary>
    /// 动态令牌序列号
    /// </summary>
    public string SerialNumber { get; set; } = string.Empty;
    /// <summary>
    /// 令牌密钥
    /// </summary>
    public string AuthKey { get; set; } = string.Empty;
    /// <summary>
    /// 漂移值
    /// </summary>
    public int LastDrift { get; set; }
    /// <summary>
    /// 成功值
    /// </summary>
    public int LastSuccess { get; set; }
    /// <summary>
    /// 动态令牌类型
    /// </summary>
    public OTPTypeType OTPType { get; set; }
}
