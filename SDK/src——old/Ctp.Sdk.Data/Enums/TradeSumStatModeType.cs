namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易统计表按范围统计方式类型
/// </summary>
public enum TradeSumStatModeType : byte
{
    /// <summary>
    ///按合约统计
    /// </summary>
    Instrument = (byte)'1',
    /// <summary>
    ///按产品统计
    /// </summary>
    Product = (byte)'2',
    /// <summary>
    ///按交易所统计
    /// </summary>
    Exchange = (byte)'3',
}
