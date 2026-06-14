namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个挂牌基准价类型类型
/// </summary>
public enum BasisPriceTypeType : byte
{
    /// <summary>
    ///上一合约结算价
    /// </summary>
    LastSettlement = (byte)'1',
    /// <summary>
    ///上一合约收盘价
    /// </summary>
    LaseClose = (byte)'2',
}
