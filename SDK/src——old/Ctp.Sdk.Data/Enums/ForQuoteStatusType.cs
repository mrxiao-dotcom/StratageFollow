namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个询价状态类型
/// </summary>
public enum ForQuoteStatusType : byte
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
