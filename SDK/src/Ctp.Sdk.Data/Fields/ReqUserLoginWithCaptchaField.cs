namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 用户发出带图形验证码的登录请求请求
/// </summary>
public class ReqUserLoginWithCaptchaField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; } = string.Empty;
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
    /// 图形验证码的文字内容
    /// </summary>
    public string Captcha { get; set; } = string.Empty;
    /// <summary>
    /// 终端IP端口
    /// </summary>
    public int ClientIPPort { get; set; }
    /// <summary>
    /// 终端IP地址
    /// </summary>
    public string ClientIPAddress { get; set; } = string.Empty;
}
