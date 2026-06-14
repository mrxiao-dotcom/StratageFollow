namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个转账有效标志类型
/// </summary>
public enum TransferValidFlagType : byte
{
    /// <summary>
    ///无效或失败
    /// </summary>
    Invalid = (byte)'0',
    /// <summary>
    ///有效
    /// </summary>
    Valid = (byte)'1',
    /// <summary>
    ///冲正
    /// </summary>
    Reverse = (byte)'2',
}
