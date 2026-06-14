namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个套接字连接方式类型
/// </summary>
public enum ConnectModeType : byte
{
    /// <summary>
    ///短连接
    /// </summary>
    ShortConnect = (byte)'0',
    /// <summary>
    ///长连接
    /// </summary>
    LongConnect = (byte)'1',
}
