namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇成功标志类型
/// </summary>
public enum FBEResultFlagType : byte
{
    /// <summary>
    ///成功
    /// </summary>
    Success = (byte)'0',
    /// <summary>
    ///账户余额不足
    /// </summary>
    InsufficientBalance = (byte)'1',
    /// <summary>
    ///交易结果未知
    /// </summary>
    UnknownTrading = (byte)'8',
    /// <summary>
    ///失败
    /// </summary>
    Fail = (byte)'x',
}
