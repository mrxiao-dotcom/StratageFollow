namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个出入金类型类型
/// </summary>
public enum FundIOTypeEnType : byte
{
    /// <summary>
    ///Deposit/Withdrawal
    /// </summary>
    FundIO = (byte)'1',
    /// <summary>
    ///Bank-Futures Transfer
    /// </summary>
    Transfer = (byte)'2',
    /// <summary>
    ///Bank-Futures FX Exchange
    /// </summary>
    SwapCurrency = (byte)'3',
}
