namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// api握手请求
/// </summary>
public class ReqApiHandshakeField
{
    /// <summary>
    /// api与front通信密钥版本号
    /// </summary>
    public string CryptoKeyVersion { get; set; } = string.Empty;
}
