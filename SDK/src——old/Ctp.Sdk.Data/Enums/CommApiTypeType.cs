namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个通讯API类型类型
/// </summary>
public enum CommApiTypeType : byte
{
    /// <summary>
    ///客户端
    /// </summary>
    Client = (byte)'1',
    /// <summary>
    ///服务端
    /// </summary>
    Server = (byte)'2',
    /// <summary>
    ///交易系统的UserApi
    /// </summary>
    UserApi = (byte)'3',
}
