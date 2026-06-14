namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个密码类型类型
/// </summary>
public enum PasswordTypeType : byte
{
    /// <summary>
    ///交易密码
    /// </summary>
    Trade = (byte)'1',
    /// <summary>
    ///资金密码
    /// </summary>
    Account = (byte)'2',
}
