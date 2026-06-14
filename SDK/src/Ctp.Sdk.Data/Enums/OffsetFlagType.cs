namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个开平标志类型
/// </summary>
public enum OffsetFlagType : byte
{
    /// <summary>
    /// 开仓
    /// </summary>
    Open = (byte)'0',
    /// <summary>
    /// 平仓
    /// </summary>
    Close = (byte)'1',
    /// <summary>
    /// 强平
    /// </summary>
    ForceClose = (byte)'2',
    /// <summary>
    /// 平今
    /// </summary>
    CloseToday = (byte)'3',
    /// <summary>
    /// 平昨
    /// </summary>
    CloseYesterday = (byte)'4',
    /// <summary>
    /// 强减
    /// </summary>
    ForceOff = (byte)'5',
    /// <summary>
    /// 本地强平
    /// </summary>
    LocalForceClose = (byte)'6'
}
