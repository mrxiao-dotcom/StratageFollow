namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个预约开户状态类型
/// </summary>
public enum ReserveOpenAccStasType : byte
{
    /// <summary>
    ///等待处理中
    /// </summary>
    Processing = (byte)'0',
    /// <summary>
    ///已撤销
    /// </summary>
    Cancelled = (byte)'1',
    /// <summary>
    ///已开户
    /// </summary>
    Opened = (byte)'2',
    /// <summary>
    ///无效请求
    /// </summary>
    Invalid = (byte)'3',
}
