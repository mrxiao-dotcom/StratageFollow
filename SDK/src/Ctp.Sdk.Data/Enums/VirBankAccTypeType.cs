namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个银行帐户类型类型
/// </summary>
public enum VirBankAccTypeType : byte
{
    /// <summary>
    ///存折
    /// </summary>
    BankBook = (byte)'1',
    /// <summary>
    ///储蓄卡
    /// </summary>
    BankCard = (byte)'2',
    /// <summary>
    ///信用卡
    /// </summary>
    CreditCard = (byte)'3',
}
