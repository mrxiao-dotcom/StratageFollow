namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个审核状态类型
/// </summary>
public enum AMLCheckStatusType : byte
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
    ///拒绝上报
    /// </summary>
    RefuseReport = (byte)'3',
}
