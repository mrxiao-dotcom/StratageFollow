namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个期商冲正标志类型
/// </summary>
public enum BrokerRepealFlagType : byte
{
    /// <summary>
    ///期商无需自动冲正
    /// </summary>
    BrokerNotNeedRepeal = (byte)'0',
    /// <summary>
    ///期商待自动冲正
    /// </summary>
    BrokerWaitingRepeal = (byte)'1',
    /// <summary>
    ///期商已自动冲正
    /// </summary>
    BrokerBeenRepealed = (byte)'2',
}
