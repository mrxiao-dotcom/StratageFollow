namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个费用支付标志类型
/// </summary>
public enum FeePayFlagType : byte
{
    /// <summary>
    ///由受益方支付费用
    /// </summary>
    BEN = (byte)'0',
    /// <summary>
    ///由发送方支付费用
    /// </summary>
    OUR = (byte)'1',
    /// <summary>
    ///由发送方支付发起的费用，受益方支付接受的费用
    /// </summary>
    SHA = (byte)'2',
}
