namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投机套保标志类型
/// </summary>
public enum HedgeFlagEnType : byte
{
    /// <summary>
    ///Speculation
    /// </summary>
    Speculation = (byte)'1',
    /// <summary>
    ///Arbitrage
    /// </summary>
    Arbitrage = (byte)'2',
    /// <summary>
    ///Hedge
    /// </summary>
    Hedge = (byte)'3',
}
