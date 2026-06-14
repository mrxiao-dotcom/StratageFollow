namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易编码类型类型
/// </summary>
public enum ExClientIdTypeType : byte
{
    /// <summary>
    ///套保
    /// </summary>
    Hedge = (byte)'1',
    /// <summary>
    ///套利
    /// </summary>
    Arbitrage = (byte)'2',
    /// <summary>
    ///投机
    /// </summary>
    Speculation = (byte)'3',
}
