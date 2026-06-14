namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个开销户类别类型
/// </summary>
public enum OpenOrDestroyType : byte
{
    /// <summary>
    ///开户
    /// </summary>
    Open = (byte)'1',
    /// <summary>
    ///销户
    /// </summary>
    Destroy = (byte)'0',
}
