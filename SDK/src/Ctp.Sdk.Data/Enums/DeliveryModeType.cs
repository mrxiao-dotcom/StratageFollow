namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交割方式类型
/// </summary>
public enum DeliveryModeType : byte
{
    /// <summary>
    ///现金交割
    /// </summary>
    CashDeliv = (byte)'1',
    /// <summary>
    ///实物交割
    /// </summary>
    CommodityDeliv = (byte)'2',
}
