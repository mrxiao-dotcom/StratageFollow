namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个经纪公司数据同步状态类型
/// </summary>
public enum BrokerDataSyncStatusType : byte
{
    /// <summary>
    ///已同步
    /// </summary>
    Synchronized = (byte)'1',
    /// <summary>
    ///同步中
    /// </summary>
    Synchronizing = (byte)'2',
}
