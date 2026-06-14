using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询经纪公司用户事件
/// </summary>
public class QryBrokerUserEventField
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
}
