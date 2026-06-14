namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇返回成功标志类型
/// </summary>
public enum ResFlagType : byte
{
    /// <summary>
    ///成功
    /// </summary>
    Success = (byte)'0',
    /// <summary>
    ///账户余额不足
    /// </summary>
    InsuffiCient = (byte)'1',
    /// <summary>
    ///交易结果未知
    /// </summary>
    UnKnown = (byte)'8',
}
