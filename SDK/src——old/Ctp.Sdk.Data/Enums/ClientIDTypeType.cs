namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易编码类型类型
/// </summary>
public enum ClientIdTypeType : byte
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
    /// <summary>
    ///做市商
    /// </summary>
    MarketMaker = (byte)'5',
}
