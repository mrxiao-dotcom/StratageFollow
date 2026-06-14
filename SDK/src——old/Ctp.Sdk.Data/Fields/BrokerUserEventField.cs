using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询经纪公司用户事件
/// </summary>
public class BrokerUserEventField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 用户事件类型
    /// </summary>
    public UserEventTypeType UserEventType { get; set; }
    /// <summary>
    /// 用户事件序号
    /// </summary>
    public int EventSequenceNo { get; set; }
    /// <summary>
    /// 事件发生日期
    /// </summary>
    public string EventDate { get; set; } = string.Empty;
    /// <summary>
    /// 事件发生时间
    /// </summary>
    public string EventTime { get; set; } = string.Empty;
    /// <summary>
    /// 用户事件信息
    /// </summary>
    public string UserEventInfo { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
