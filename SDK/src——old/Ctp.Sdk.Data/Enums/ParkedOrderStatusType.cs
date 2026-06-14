namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个预埋单状态类型
/// </summary>
public enum ParkedOrderStatusType : byte
{
    /// <summary>
    ///未发送
    /// </summary>
    NotSend = (byte)'1',
    /// <summary>
    ///已发送
    /// </summary>
    Send = (byte)'2',
    /// <summary>
    ///已删除
    /// </summary>
    Deleted = (byte)'3'
}
