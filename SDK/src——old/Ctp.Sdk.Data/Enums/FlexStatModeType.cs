namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个产品合约统计方式类型
/// </summary>
public enum FlexStatModeType : byte
{
    /// <summary>
    ///产品统计
    /// </summary>
    Product = (byte)'1',
    /// <summary>
    ///交易所统计
    /// </summary>
    Exchange = (byte)'2',
    /// <summary>
    ///统计所有
    /// </summary>
    All = (byte)'3',
}
