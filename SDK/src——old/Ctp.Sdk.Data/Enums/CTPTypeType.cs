namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个CTP交易系统类型类型
/// </summary>
public enum CTPTypeType : byte
{
    /// <summary>
    ///未知类型
    /// </summary>
    Unkown = (byte)'0',
    /// <summary>
    ///主中心
    /// </summary>
    MainCenter = (byte)'1',
    /// <summary>
    ///备中心
    /// </summary>
    BackUp = (byte)'2',
}
