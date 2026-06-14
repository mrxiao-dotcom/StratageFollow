namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个生效状态类型
/// </summary>
public enum UsedStatusType : byte
{
    /// <summary>
    ///未生效
    /// </summary>
    Unused = (byte)'0',
    /// <summary>
    ///已生效
    /// </summary>
    Used = (byte)'1',
    /// <summary>
    ///生效失败
    /// </summary>
    Fail = (byte)'2',
}
