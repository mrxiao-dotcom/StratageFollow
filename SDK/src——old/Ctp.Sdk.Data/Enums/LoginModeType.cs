namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个登录模式类型
/// </summary>
public enum LoginModeType : byte
{
    /// <summary>
    ///交易
    /// </summary>
    Trade = (byte)'0',
    /// <summary>
    ///转账
    /// </summary>
    Transfer = (byte)'1',
}
