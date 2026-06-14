namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户事件通知信息
/// </summary>
public class TradingNoticeInfoField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 发送时间
    /// </summary>
    public string SendTime { get; set; } = string.Empty;
    /// <summary>
    /// 消息正文
    /// </summary>
    public string FieldContent { get; set; } = string.Empty;
    /// <summary>
    /// 序列系列号
    /// </summary>
    public short SequenceSeries { get; set; }
    /// <summary>
    /// 序列号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
}
