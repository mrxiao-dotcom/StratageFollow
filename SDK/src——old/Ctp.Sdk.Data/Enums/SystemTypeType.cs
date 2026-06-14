namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个应用系统类型类型
/// </summary>
public enum SystemTypeType : byte
{
    /// <summary>
    ///银期转帐
    /// </summary>
    FutureBankTransfer = (byte)'0',
    /// <summary>
    ///银证转帐
    /// </summary>
    StockBankTransfer = (byte)'1',
    /// <summary>
    ///第三方存管
    /// </summary>
    TheThirdPartStore = (byte)'2',
}
