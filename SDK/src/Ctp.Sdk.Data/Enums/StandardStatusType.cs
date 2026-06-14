namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个规范状态类型
/// </summary>
public enum StandardStatusType : byte
{
    /// <summary>
    ///已规范
    /// </summary>
    Standard = (byte)'0',
    /// <summary>
    ///未规范
    /// </summary>
    NonStandard = (byte)'1',
}
