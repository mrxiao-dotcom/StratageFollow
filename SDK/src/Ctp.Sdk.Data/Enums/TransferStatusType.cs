namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个转账交易状态类型
/// </summary>
public enum TransferStatusType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Normal = (byte)'0',
    /// <summary>
    ///被冲正
    /// </summary>
    Repealed = (byte)'1',
}
