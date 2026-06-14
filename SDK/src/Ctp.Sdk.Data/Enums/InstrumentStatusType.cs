namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个合约交易状态类型
/// </summary>
public enum InstrumentStatusType : byte
{
    /// <summary>
    ///开盘前
    /// </summary>
    BeforeTrading = (byte)'0',
    /// <summary>
    ///非交易
    /// </summary>
    NoTrading = (byte)'1',
    /// <summary>
    ///连续交易
    /// </summary>
    Continous = (byte)'2',
    /// <summary>
    ///集合竞价报单
    /// </summary>
    AuctionOrdering = (byte)'3',
    /// <summary>
    ///集合竞价价格平衡
    /// </summary>
    AuctionBalance = (byte)'4',
    /// <summary>
    ///集合竞价撮合
    /// </summary>
    AuctionMatch = (byte)'5',
    /// <summary>
    ///收盘
    /// </summary>
    Closed = (byte)'6',
    /// <summary>
    /// 交易业务处理
    /// </summary>
    TransactionProcessing = (byte)'7',
}
