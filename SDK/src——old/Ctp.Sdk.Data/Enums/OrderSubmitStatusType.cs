namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个报单提交状态类型
/// </summary>
public enum OrderSubmitStatusType : byte
{
    /// <summary>
    ///已经提交 
    /// </summary>
    InsertSubmitted = (byte)'0',
    /// <summary>
    ///撤单已经提交
    /// </summary>
    CancelSubmitted = (byte)'1',
    /// <summary>
    ///修改已经提交
    /// </summary>
    ModifySubmitted = (byte)'2',
    /// <summary>
    ///已经接受
    /// </summary>
    Accepted = (byte)'3',
    /// <summary>
    ///报单已经被拒绝
    /// </summary>
    InsertRejected = (byte)'4',
    /// <summary>
    ///撤单已经被拒绝
    /// </summary>
    CancelRejected = (byte)'5',
    /// <summary>
    ///改单已经被拒绝
    /// </summary>
    ModifyRejected = (byte)'6'
}
