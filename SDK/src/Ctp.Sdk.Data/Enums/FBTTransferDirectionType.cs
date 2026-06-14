namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银期转帐方向类型
/// </summary>
public enum FBTTransferDirectionType : byte
{
    /// <summary>
    ///入金，银行转期货
    /// </summary>
    FromBankToFuture = (byte)'1',
    /// <summary>
    ///出金，期货转银行
    /// </summary>
    FromFutureToBank = (byte)'2',
}
