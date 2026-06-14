namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个发送方式类型
/// </summary>
public enum SendMethodType : byte
{
    /// <summary>
    ///文件发送
    /// </summary>
    ByAPI = (byte)'1',
    /// <summary>
    ///电子发送
    /// </summary>
    ByFile = (byte)'2',
}
