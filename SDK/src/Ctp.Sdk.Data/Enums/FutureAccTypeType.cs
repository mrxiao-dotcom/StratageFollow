namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个期货公司帐号类型类型
/// </summary>
public enum FutureAccTypeType : byte
{
    /// <summary>
    ///银行存折
    /// </summary>
    BankBook = (byte)'1',
    /// <summary>
    ///储蓄卡
    /// </summary>
    SavingCard = (byte)'2',
    /// <summary>
    ///信用卡
    /// </summary>
    CreditCard = (byte)'3',
}
