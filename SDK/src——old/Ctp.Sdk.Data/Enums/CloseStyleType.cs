namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个平仓方式类型
/// </summary>
public enum CloseStyleType : byte
{
    /// <summary>
    ///先开先平
    /// </summary>
    Close = (byte)'0',
    /// <summary>
    ///先平今再平昨
    /// </summary>
    CloseToday = (byte)'1',
}
