namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个保证金价格类型类型
/// </summary>
public enum MarginPriceTypeType : byte
{
    /// <summary>
    ///昨结算价
    /// </summary>
    PreSettlementPrice = (byte)'1',
    /// <summary>
    ///最新价
    /// </summary>
    SettlementPrice = (byte)'2',
    /// <summary>
    ///成交均价
    /// </summary>
    AveragePrice = (byte)'3',
    /// <summary>
    ///开仓价
    /// </summary>
    OpenPrice = (byte)'4',
}
