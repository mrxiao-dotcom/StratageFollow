namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易所公告
/// </summary>
public class BulletinField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 公告编号
    /// </summary>
    public int BulletinId { get; set; }
    /// <summary>
    /// 序列号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 公告类型
    /// </summary>
    public string NewsType { get; set; } = string.Empty;
    /// <summary>
    /// 紧急程度
    /// </summary>
    public char NewsUrgency { get; set; }
    /// <summary>
    /// 发送时间
    /// </summary>
    public string SendTime { get; set; } = string.Empty;
    /// <summary>
    /// 消息摘要
    /// </summary>
    public string Abstract { get; set; } = string.Empty;
    /// <summary>
    /// 消息来源
    /// </summary>
    public string ComeFrom { get; set; } = string.Empty;
    /// <summary>
    /// 消息正文
    /// </summary>
    public string Content { get; set; } = string.Empty;
    /// <summary>
    /// WEB地址
    /// </summary>
    public string URLLink { get; set; } = string.Empty;
    /// <summary>
    /// 市场代码
    /// </summary>
    public string MarketId { get; set; } = string.Empty;
}
