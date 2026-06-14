namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇已交易标志类型
/// </summary>
public enum FBEAlreadyTradeType : byte
{
    /// <summary>
    ///未交易
    /// </summary>
    NotTrade = (byte)'0',
    /// <summary>
    ///已交易
    /// </summary>
    Trade = (byte)'1',
}
