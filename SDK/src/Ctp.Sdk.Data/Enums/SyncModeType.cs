namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个套接字通信方式类型
/// </summary>
public enum SyncModeType : byte
{
    /// <summary>
    ///异步
    /// </summary>
    ASync = (byte)'0',
    /// <summary>
    ///同步
    /// </summary>
    Sync = (byte)'1',
}
