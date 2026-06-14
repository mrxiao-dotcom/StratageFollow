namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个统计方式类型
/// </summary>
public enum StatModeType : byte
{
    /// <summary>
    ///----
    /// </summary>
    Non = (byte)'0',
    /// <summary>
    ///按合约统计
    /// </summary>
    Instrument = (byte)'1',
    /// <summary>
    ///按产品统计
    /// </summary>
    Product = (byte)'2',
    /// <summary>
    ///按投资者统计
    /// </summary>
    Investor = (byte)'3',
}
