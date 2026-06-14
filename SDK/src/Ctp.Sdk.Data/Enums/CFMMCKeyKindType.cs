namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个动态密钥类别(保证金监管)类型
/// </summary>
public enum CFMMCKeyKindType : byte
{
    /// <summary>
    ///主动请求更新
    /// </summary>
    REQUEST = (byte)'R',
    /// <summary>
    ///CFMMC自动更新
    /// </summary>
    AUTO = (byte)'A',
    /// <summary>
    ///CFMMC手动更新
    /// </summary>
    MANUAL = (byte)'M',
}
