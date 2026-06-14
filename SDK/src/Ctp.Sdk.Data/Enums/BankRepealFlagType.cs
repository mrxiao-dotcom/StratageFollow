namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银行冲正标志类型
/// </summary>
public enum BankRepealFlagType : byte
{
    /// <summary>
    ///银行无需自动冲正
    /// </summary>
    BankNotNeedRepeal = (byte)'0',
    /// <summary>
    ///银行待自动冲正
    /// </summary>
    BankWaitingRepeal = (byte)'1',
    /// <summary>
    ///银行已自动冲正
    /// </summary>
    BankBeenRepealed = (byte)'2',
}
