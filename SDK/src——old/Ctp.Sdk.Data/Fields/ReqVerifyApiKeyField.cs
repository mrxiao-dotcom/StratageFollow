namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// api给front的验证key的请求
/// </summary>
public class ReqVerifyApiKeyField
{
    /// <summary>
    /// 握手回复数据长度
    /// </summary>
    public int ApiHandshakeDataLen { get; set; }
    /// <summary>
    /// 握手回复数据
    /// </summary>
    public string ApiHandshakeData { get; set; } = string.Empty;
}
