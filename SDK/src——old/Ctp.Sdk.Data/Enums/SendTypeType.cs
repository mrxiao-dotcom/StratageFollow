namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个报送状态类型
/// </summary>
public enum SendTypeType : byte
{
    /// <summary>
    ///未发送
    /// </summary>
    NoSend = (byte)'0',
    /// <summary>
    ///已发送
    /// </summary>
    Sended = (byte)'1',
    /// <summary>
    ///已生成
    /// </summary>
    Generated = (byte)'2',
    /// <summary>
    ///报送失败
    /// </summary>
    SendFail = (byte)'3',
    /// <summary>
    ///接收成功
    /// </summary>
    Success = (byte)'4',
    /// <summary>
    ///接收失败
    /// </summary>
    Fail = (byte)'5',
    /// <summary>
    ///取消报送
    /// </summary>
    Cancel = (byte)'6',
}
