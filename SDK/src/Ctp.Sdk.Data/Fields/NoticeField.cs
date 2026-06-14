using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 客户通知
/// </summary>
public class NoticeField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 消息正文
    /// </summary>
    public string Content { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司通知内容序列号
    /// </summary>
    public string SequenceLabel { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public NoticeField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public NoticeField(CThostFtdcNoticeField notice)
    {
        BrokerId = notice.BrokerId;
        Content = notice.Content;
        SequenceLabel = notice.SequenceLabel;
    }
}
