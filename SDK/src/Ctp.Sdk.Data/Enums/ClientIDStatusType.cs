namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个交易编码状态类型
/// </summary>
public enum ClientIdStatusType : byte
{
    /// <summary>
    ///未申请
    /// </summary>
    NoApply = (byte)'1',
    /// <summary>
    ///已提交申请
    /// </summary>
    Submited = (byte)'2',
    /// <summary>
    ///已发送申请
    /// </summary>
    Sended = (byte)'3',
    /// <summary>
    ///完成
    /// </summary>
    Success = (byte)'4',
    /// <summary>
    ///拒绝
    /// </summary>
    Refuse = (byte)'5',
    /// <summary>
    ///已撤销编码
    /// </summary>
    Cancel = (byte)'6',
}
