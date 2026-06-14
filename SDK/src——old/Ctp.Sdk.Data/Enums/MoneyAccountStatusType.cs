namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个资金账户状态类型
/// </summary>
public enum MoneyAccountStatusType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Normal = (byte)'0',
    /// <summary>
    ///销户
    /// </summary>
    Cancel = (byte)'1',
}
