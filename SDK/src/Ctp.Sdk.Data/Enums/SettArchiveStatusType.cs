namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个结算确认数据归档状态类型
/// </summary>
public enum SettArchiveStatusType : byte
{
    /// <summary>
    ///未归档数据
    /// </summary>
    UnArchived = (byte)'0',
    /// <summary>
    ///数据归档中
    /// </summary>
    Archiving = (byte)'1',
    /// <summary>
    ///已归档数据
    /// </summary>
    Archived = (byte)'2',
    /// <summary>
    ///归档数据失败
    /// </summary>
    ArchiveFail = (byte)'3',
}
