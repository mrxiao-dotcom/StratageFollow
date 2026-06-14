namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个品种进入交易状态原因类型
/// </summary>
public enum InstStatusEnterReasonType : byte
{
    /// <summary>
    ///自动切换
    /// </summary>
    Automatic = (byte)'1',
    /// <summary>
    ///手动切换
    /// </summary>
    Manual = (byte)'2',
    /// <summary>
    ///熔断
    /// </summary>
    Fuse = (byte)'3',
}
