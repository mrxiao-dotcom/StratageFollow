namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个动态令牌类型类型
/// </summary>
public enum OTPTypeType : byte
{
    /// <summary>
    ///无动态令牌
    /// </summary>
    NONE = (byte)'0',
    /// <summary>
    ///时间令牌
    /// </summary>
    TOTP = (byte)'1',
}
