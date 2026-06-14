namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个账户来源类型
/// </summary>
public enum BankAcountOriginType : byte
{
    /// <summary>
    ///手工录入
    /// </summary>
    ByAccProperty = (byte)'0',
    /// <summary>
    ///银期转账
    /// </summary>
    ByFBTransfer = (byte)'1',
}
