namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个换汇发送标志类型
/// </summary>
public enum FBEReqFlagType : byte
{
    /// <summary>
    ///未处理
    /// </summary>
    UnProcessed = (byte)'0',
    /// <summary>
    ///等待发送
    /// </summary>
    WaitSend = (byte)'1',
    /// <summary>
    ///发送成功
    /// </summary>
    SendSuccess = (byte)'2',
    /// <summary>
    ///发送失败
    /// </summary>
    SendFailed = (byte)'3',
    /// <summary>
    ///等待重发
    /// </summary>
    WaitReSend = (byte)'4',
}
