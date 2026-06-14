namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个密钥类型类型
/// </summary>
public enum PassWordKeyTypeType : byte
{
    /// <summary>
    ///交换密钥
    /// </summary>
    ExchangeKey = (byte)'0',
    /// <summary>
    ///密码密钥
    /// </summary>
    PassWordKey = (byte)'1',
    /// <summary>
    ///MAC密钥
    /// </summary>
    MACKey = (byte)'2',
    /// <summary>
    ///报文密钥
    /// </summary>
    MessageKey = (byte)'3',
}
