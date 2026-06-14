namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个数据同步状态类型
/// </summary>
public enum DataSyncStatusType : byte
{
    /// <summary>
    ///未同步
    /// </summary>
    Asynchronous = (byte)'1',
    /// <summary>
    ///同步中
    /// </summary>
    Synchronizing = (byte)'2',
    /// <summary>
    ///已同步
    /// </summary>
    Synchronized = (byte)'3',
}
