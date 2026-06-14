namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个报单操作状态类型
/// </summary>
public enum OrderActionStatusType : byte
{
    /// <summary>
    ///已经提交
    /// </summary>
    Submitted = (byte)'a',
    /// <summary>
    ///已经接受
    /// </summary>
    Accepted = (byte)'b',
    /// <summary>
    ///已经被拒绝
    /// </summary>
    Rejected = (byte)'c',
}
