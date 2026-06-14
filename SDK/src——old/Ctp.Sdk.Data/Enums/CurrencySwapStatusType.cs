namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个申请状态类型
/// </summary>
public enum CurrencySwapStatusType : byte
{
    /// <summary>
    ///已录入
    /// </summary>
    Entry = (byte)'1',
    /// <summary>
    ///已审核
    /// </summary>
    Approve = (byte)'2',
    /// <summary>
    ///已拒绝
    /// </summary>
    Refuse = (byte)'3',
    /// <summary>
    ///已撤销
    /// </summary>
    Revoke = (byte)'4',
    /// <summary>
    ///已发送
    /// </summary>
    Send = (byte)'5',
    /// <summary>
    ///换汇成功
    /// </summary>
    Success = (byte)'6',
    /// <summary>
    ///换汇失败
    /// </summary>
    Failure = (byte)'7',
}
