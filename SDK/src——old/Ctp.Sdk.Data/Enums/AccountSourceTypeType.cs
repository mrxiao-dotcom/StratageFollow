namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资金账户来源类型
/// </summary>
public enum AccountSourceTypeType : byte
{
    /// <summary>
    ///银期同步
    /// </summary>
    FBTransfer = (byte)'0',
    /// <summary>
    ///手工录入
    /// </summary>
    ManualEntry = (byte)'1',
}
