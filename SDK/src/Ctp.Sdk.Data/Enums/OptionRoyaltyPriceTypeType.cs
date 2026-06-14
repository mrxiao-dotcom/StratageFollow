namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个期权权利金价格类型类型
/// </summary>
public enum OptionRoyaltyPriceTypeType : byte
{
    /// <summary>
    ///昨结算价
    /// </summary>
    PreSettlementPrice = (byte)'1',
    /// <summary>
    ///开仓价
    /// </summary>
    OpenPrice = (byte)'4',
    /// <summary>
    ///最新价与昨结算价较大值
    /// </summary>
    MaxPreSettlementPrice = (byte)'5',
}
