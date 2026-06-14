namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 登录信息
/// </summary>
public class LoginInfoField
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
    /// 系统名称
    /// </summary>
    public string SystemName { get; set; } = string.Empty;
    /// <summary>
    /// 密码,已弃用
    /// </summary>
    public string PasswordDeprecated { get; set; } = string.Empty;
    /// <summary>
    /// 最大报单引用
    /// </summary>
    public string MaxOrderRef { get; set; } = string.Empty;
    /// <summary>
    /// 上期所时间
    /// </summary>
    public string SHFETime { get; set; } = string.Empty;
    /// <summary>
    /// 大商所时间
    /// </summary>
    public string DCETime { get; set; } = string.Empty;
    /// <summary>
    /// 郑商所时间
    /// </summary>
    public string CZCETime { get; set; } = string.Empty;
    /// <summary>
    /// 中金所时间
    /// </summary>
    public string FFEXTime { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 动态密码
    /// </summary>
    public string OneTimePassword { get; set; } = string.Empty;
    /// <summary>
    /// 能源中心时间
    /// </summary>
    public string INETime { get; set; } = string.Empty;
    /// <summary>
    /// 查询时是否需要流控
    /// </summary>
    public int IsQryControl { get; set; }
    /// <summary>
    /// 登录备注
    /// </summary>
    public string LoginRemark { get; set; } = string.Empty;
    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
}
