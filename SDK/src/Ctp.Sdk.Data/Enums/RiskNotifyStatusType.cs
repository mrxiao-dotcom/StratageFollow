namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个风险通知状态类型
/// </summary>
public enum RiskNotifyStatusType : byte
{
    /// <summary>
    ///未生成
    /// </summary>
    NotGen = (byte)'0',
    /// <summary>
    ///已生成未发送
    /// </summary>
    Generated = (byte)'1',
    /// <summary>
    ///发送失败
    /// </summary>
    SendError = (byte)'2',
    /// <summary>
    ///已发送未接收
    /// </summary>
    SendOk = (byte)'3',
    /// <summary>
    ///已接收未确认
    /// </summary>
    Received = (byte)'4',
    /// <summary>
    ///已确认
    /// </summary>
    Confirmed = (byte)'5',
}
