namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个有效标志类型
/// </summary>
public enum AvailabilityFlagType : byte
{
    /// <summary>
    ///未确认
    /// </summary>
    Invalid = (byte)'0',
    /// <summary>
    ///有效
    /// </summary>
    Valid = (byte)'1',
    /// <summary>
    ///冲正
    /// </summary>
    Repeal = (byte)'2',
}
