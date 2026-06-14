namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资金状态类型
/// </summary>
public enum FundStatusType : byte
{
    /// <summary>
    ///已录入
    /// </summary>
    Record = (byte)'1',
    /// <summary>
    ///已复核
    /// </summary>
    Check = (byte)'2',
    /// <summary>
    ///已冲销
    /// </summary>
    Charge = (byte)'3',
}
