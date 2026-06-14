namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个同步类型类型
/// </summary>
public enum SyncTypeType : byte
{
    /// <summary>
    ///一次同步
    /// </summary>
    OneOffSync = (byte)'0',
    /// <summary>
    ///定时同步
    /// </summary>
    TimerSync = (byte)'1',
    /// <summary>
    ///定时完全同步
    /// </summary>
    TimerFullSync = (byte)'2',
}
