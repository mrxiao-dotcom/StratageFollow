namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个动态令牌状态类型
/// </summary>
public enum OTPStatusType : byte
{
    /// <summary>
    ///未使用
    /// </summary>
    Unused = (byte)'0',
    /// <summary>
    ///已使用
    /// </summary>
    Used = (byte)'1',
    /// <summary>
    ///注销
    /// </summary>
    Disuse = (byte)'2',
}
