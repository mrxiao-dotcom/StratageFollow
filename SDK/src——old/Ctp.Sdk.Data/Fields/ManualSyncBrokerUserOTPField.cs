using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 手工同步用户动态令牌
/// </summary>
public class ManualSyncBrokerUserOTPField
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
    /// 动态令牌类型
    /// </summary>
    public OTPTypeType OTPType { get; set; }
    /// <summary>
    /// 第一个动态密码
    /// </summary>
    public string FirstOTP { get; set; } = string.Empty;
    /// <summary>
    /// 第二个动态密码
    /// </summary>
    public string SecondOTP { get; set; } = string.Empty;
}
