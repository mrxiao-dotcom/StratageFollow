namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资金类型类型
/// </summary>
public enum FundTypeEnType : byte
{
    /// <summary>
    ///Bank Deposit
    /// </summary>
    Deposite = (byte)'1',
    /// <summary>
    ///Payment/Fee
    /// </summary>
    ItemFund = (byte)'2',
    /// <summary>
    ///Brokerage Adj
    /// </summary>
    Company = (byte)'3',
    /// <summary>
    ///Internal Transfer
    /// </summary>
    InnerTransfer = (byte)'4',
}
