using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户事件通知
/// </summary>
public class TradingNoticeField
{

    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者范围
    /// </summary>
    public InvestorRangeType InvestorRange { get; set; }
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 序列系列号
    /// </summary>
    public short SequenceSeries { get; set; }
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 发送时间
    /// </summary>
    public string SendTime { get; set; } = string.Empty;
    /// <summary>
    /// 序列号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 消息正文
    /// </summary>
    public string FieldContent { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public TradingNoticeField()
    {
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradingNotice"></param>
    public TradingNoticeField(CThostFtdcTradingNoticeField tradingNotice)
    {
        BrokerId = tradingNotice.BrokerId;
        InvestorRange = tradingNotice.InvestorRange;
        InvestorId = tradingNotice.InvestorId;
        SequenceSeries = tradingNotice.SequenceSeries;
        UserId = tradingNotice.UserId;
        SendTime = tradingNotice.SendTime;
        SequenceNo = tradingNotice.SequenceNo;
        FieldContent = tradingNotice.FieldContent;
        InvestUnitId = tradingNotice.InvestUnitId;
    }
}
