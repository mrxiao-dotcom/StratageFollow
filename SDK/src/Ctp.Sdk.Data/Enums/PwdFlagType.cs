namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个密码核对标志类型
/// </summary>
public enum PwdFlagType : byte
{
    /// <summary>
    ///不核对
    /// </summary>
    NoCheck = (byte)'0',
    /// <summary>
    ///明文核对
    /// </summary>
    BlankCheck = (byte)'1',
    /// <summary>
    ///密文核对
    /// </summary>
    EncryptCheck = (byte)'2',
}
