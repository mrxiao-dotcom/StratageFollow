namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个报单状态类型
/// </summary>
public enum OrderStatusType : byte
{
    /// <summary>
    /// 全部成交
    /// </summary>
    AllTraded = (byte)'0',
    /// <summary>
    /// 部分成交还在队列中
    /// </summary>
    PartTradedQueueing = (byte)'1',
    /// <summary>
    /// 部分成交不在队列中
    /// </summary>
    PartTradedNotQueueing = (byte)'2',
    /// <summary>
    /// 未成交还在队列中
    /// </summary>
    NoTradeQueueing = (byte)'3',
    /// <summary>
    /// 未成交不在队列中
    /// </summary>
    NoTradeNotQueueing = (byte)'4',
    /// <summary>
    /// 撤单
    /// </summary>
    Canceled = (byte)'5',
    /// <summary>
    /// 未知
    /// </summary>
    Unknown = (byte)'a',
    /// <summary>
    /// 尚未触发
    /// </summary>
    NotTouched = (byte)'b',
    /// <summary>
    /// 已触发
    /// </summary>
    Touched = (byte)'c'
}
