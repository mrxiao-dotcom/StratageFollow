namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// front发给api的握手回复
/// </summary>
public class RspApiHandshakeField
{
    /// <summary>
    /// 握手回复数据长度
    /// </summary>
    public int FrontHandshakeDataLen { get; set; }
    /// <summary>
    /// 握手回复数据
    /// </summary>
    public string FrontHandshakeData { get; set; } = string.Empty;
    /// <summary>
    /// API认证是否开启
    /// </summary>
    public int IsApiAuthEnabled { get; set; }
}
