namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个开平标志类型
/// </summary>
public enum OffsetFlagEnType : byte
{
    /// <summary>
    ///Position Opening
    /// </summary>
    Open = (byte)'0',
    /// <summary>
    ///Position Close
    /// </summary>
    Close = (byte)'1',
    /// <summary>
    ///Forced Liquidation
    /// </summary>
    ForceClose = (byte)'2',
    /// <summary>
    ///Close Today
    /// </summary>
    CloseToday = (byte)'3',
    /// <summary>
    ///Close Prev.
    /// </summary>
    CloseYesterday = (byte)'4',
    /// <summary>
    ///Forced Reduction
    /// </summary>
    ForceOff = (byte)'5',
    /// <summary>
    ///Local Forced Liquidation
    /// </summary>
    LocalForceClose = (byte)'6',
}
