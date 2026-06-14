namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投机套保标志类型
/// </summary>
public enum BillHedgeFlagType : byte
{
    /// <summary>
    ///投机
    /// </summary>
    Speculation = (byte)'1',
    /// <summary>
    ///套利
    /// </summary>
    Arbitrage = (byte)'2',
    /// <summary>
    ///套保
    /// </summary>
    Hedge = (byte)'3',
}
