namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个复核级别类型
/// </summary>
public enum CheckStatusType : byte
{
    /// <summary>
    ///未复核
    /// </summary>
    Init = (byte)'0',
    /// <summary>
    ///复核中
    /// </summary>
    Checking = (byte)'1',
    /// <summary>
    ///已复核
    /// </summary>
    Checked = (byte)'2',
    /// <summary>
    ///拒绝
    /// </summary>
    Refuse = (byte)'3',
    /// <summary>
    ///作废
    /// </summary>
    Cancel = (byte)'4',
}
