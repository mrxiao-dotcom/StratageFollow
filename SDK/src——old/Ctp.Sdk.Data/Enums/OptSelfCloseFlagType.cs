namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个期权行权的头寸是否自对冲类型
/// </summary>
public enum OptSelfCloseFlagType : byte
{
    /// <summary>
    ///自对冲期权仓位
    /// </summary>
    CloseSelfOptionPosition = (byte)'1',
    /// <summary>
    ///保留期权仓位
    /// </summary>
    ReserveOptionPosition = (byte)'2',
    /// <summary>
    ///自对冲卖方履约后的期货仓位
    /// </summary>
    SellCloseSelfFuturePosition = (byte)'3',
    /// <summary>
    ///保留卖方履约后的期货仓位
    /// </summary>
    ReserveFuturePosition = (byte)'4',
}
