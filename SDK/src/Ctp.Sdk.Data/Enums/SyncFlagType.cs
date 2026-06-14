namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个同步标记类型
/// </summary>
public enum SyncFlagType : byte
{
    /// <summary>
    ///已同步
    /// </summary>
    Yes = (byte)'0',
    /// <summary>
    ///未同步
    /// </summary>
    No = (byte)'1',
}
