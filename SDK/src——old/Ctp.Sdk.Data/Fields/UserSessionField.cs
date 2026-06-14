namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户会话
/// </summary>
public class UserSessionField
{
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 登录日期
    /// </summary>
    public string LoginDate { get; set; } = string.Empty;
    /// <summary>
    /// 登录时间
    /// </summary>
    public string LoginTime { get; set; } = string.Empty;
    /// <summary>
    /// 用户端产品信息
    /// </summary>
    public string UserProductInfo { get; set; } = string.Empty;
    /// <summary>
    /// 接口端产品信息
    /// </summary>
    public string InterfaceProductInfo { get; set; } = string.Empty;
    /// <summary>
    /// 协议信息
    /// </summary>
    public string ProtocolInfo { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 登录备注
    /// </summary>
    public string LoginRemark { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
}
