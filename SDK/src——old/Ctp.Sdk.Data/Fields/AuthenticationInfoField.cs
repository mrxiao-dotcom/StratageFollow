using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 客户端认证信息
/// </summary>
public class AuthenticationInfoField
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
    /// 用户端产品信息
    /// </summary>
    public string UserProductInfo { get; set; } = string.Empty;
    /// <summary>
    /// 认证信息
    /// </summary>
    public string AuthInfo { get; set; } = string.Empty;
    /// <summary>
    /// 是否为认证结果
    /// </summary>
    public int IsResult { get; set; }
    /// <summary>
    /// App代码
    /// </summary>
    public string AppId { get; set; } = string.Empty;
    /// <summary>
    /// App类型
    /// 1:直连的投资者
    /// 2:为每个投资者都创建连接的中继
    /// 3:所有投资者共享一个操作员连接的中继
    /// 4:未知
    /// </summary>
    public AppTypeType AppType { get; set; }
    /// <summary>
    /// 终端IP地址
    /// </summary>
    public string ClientIPAddress { get; set; } = string.Empty;
}
