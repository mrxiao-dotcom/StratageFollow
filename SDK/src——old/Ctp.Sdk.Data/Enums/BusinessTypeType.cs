namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个业务类型类型
/// </summary>
public enum BusinessTypeType : byte
{
    /// <summary>
    ///请求
    /// </summary>
    Request = (byte)'1',
    /// <summary>
    ///应答
    /// </summary>
    Response = (byte)'2',
    /// <summary>
    ///通知
    /// </summary>
    Notice = (byte)'3',
}
