namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个连接状态类型
/// </summary>
public enum LinkStatusType : byte
{
    /// <summary>
    ///已经连接
    /// </summary>
    Connected = (byte)'1',
    /// <summary>
    ///没有连接
    /// </summary>
    Disconnected = (byte)'2',
}
