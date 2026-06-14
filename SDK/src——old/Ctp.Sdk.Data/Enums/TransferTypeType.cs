namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银期转账类型类型
/// </summary>
public enum TransferTypeType : byte
{
    /// <summary>
    ///银行转期货
    /// </summary>
    BankToFuture = (byte)'0',
    /// <summary>
    ///期货转银行
    /// </summary>
    FutureToBank = (byte)'1',
}
