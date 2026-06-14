namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个请求响应类别类型
/// </summary>
public enum ReqRspTypeType : byte
{
    /// <summary>
    ///请求
    /// </summary>
    Request = (byte)'0',
    /// <summary>
    ///响应
    /// </summary>
    Response = (byte)'1',
}
