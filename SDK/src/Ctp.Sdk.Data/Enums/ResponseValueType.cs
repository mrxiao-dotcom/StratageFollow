namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个应答类型类型
/// </summary>
public enum ResponseValueType : byte
{
    /// <summary>
    ///检查成功
    /// </summary>
    Right = (byte)'0',
    /// <summary>
    ///检查失败
    /// </summary>
    Refuse = (byte)'1',
}
