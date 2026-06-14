namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询经纪公司用户
/// </summary>
public class QryBrokerUserField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
}
