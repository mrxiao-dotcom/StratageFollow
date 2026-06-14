namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个主次用系统数据同步状态类型
/// </summary>
public enum SyncDataStatusType : byte
{
    /// <summary>
    ///未同步
    /// </summary>
    Initialize = (byte)'0',
    /// <summary>
    ///同步中
    /// </summary>
    Settlementing = (byte)'1',
    /// <summary>
    ///已同步
    /// </summary>
    Settlemented = (byte)'2',
}
