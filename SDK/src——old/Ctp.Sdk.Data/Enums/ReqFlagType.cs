namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇发送标志类型
/// </summary>
public enum ReqFlagType : byte
{
    /// <summary>
    ///未发送
    /// </summary>
    NoSend = (byte)'0',
    /// <summary>
    ///发送成功
    /// </summary>
    SendSuccess = (byte)'1',
    /// <summary>
    ///发送失败
    /// </summary>
    SendFailed = (byte)'2',
    /// <summary>
    ///等待重发
    /// </summary>
    WaitReSend = (byte)'3',
}
