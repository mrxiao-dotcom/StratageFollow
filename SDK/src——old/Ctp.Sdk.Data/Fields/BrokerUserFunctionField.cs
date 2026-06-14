using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 经纪公司用户功能权限
/// </summary>
public class BrokerUserFunctionField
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
    /// 经纪公司功能代码
    /// </summary>
    public BrokerFunctionCodeType BrokerFunctionCode { get; set; }
}
