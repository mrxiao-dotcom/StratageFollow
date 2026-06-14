namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易所属性类型
/// </summary>
public enum ExchangePropertyType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Normal = (byte)'0',
    /// <summary>
    ///根据成交生成报单
    /// </summary>
    GenOrderByTrade = (byte)'1',
}
