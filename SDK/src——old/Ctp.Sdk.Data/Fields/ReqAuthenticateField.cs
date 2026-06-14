namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 客户端认证请求
/// </summary>
public class ReqAuthenticateField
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
    /// 认证码
    /// </summary>
    public string AuthCode { get; set; } = string.Empty;
    /// <summary>
    /// App代码
    /// </summary>
    public string AppId { get; set; } = string.Empty;
}
