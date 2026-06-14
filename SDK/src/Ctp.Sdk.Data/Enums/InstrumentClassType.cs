namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个合约类型类型
/// </summary>
public enum InstrumentClassType : byte
{
    /// <summary>
    /// 一般月份合约
    /// </summary>
    Usual = (byte)'1',
    /// <summary>
    /// 临近交割合约
    /// </summary>
    Delivery = (byte)'2',
    /// <summary>
    /// 非组合合约
    /// </summary>
    NonComb = (byte)'3',
}
