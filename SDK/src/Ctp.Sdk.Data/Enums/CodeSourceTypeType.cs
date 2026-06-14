namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易编码来源类型
/// </summary>
public enum CodeSourceTypeType : byte
{
    /// <summary>
    ///统一开户(已规范)
    /// </summary>
    UnifyAccount = (byte)'0',
    /// <summary>
    ///手工录入(未规范)
    /// </summary>
    ManualEntry = (byte)'1',
}
