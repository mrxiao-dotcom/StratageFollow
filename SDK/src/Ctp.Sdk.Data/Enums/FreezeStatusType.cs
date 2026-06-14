namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个休眠状态类型
/// </summary>
public enum FreezeStatusType : byte
{
    /// <summary>
    ///活跃
    /// </summary>
    Normal = (byte)'1',
    /// <summary>
    ///休眠
    /// </summary>
    Freeze = (byte)'0',
}
