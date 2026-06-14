namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个风险通知途径类型
/// </summary>
public enum RiskNotifyMethodType : byte
{
    /// <summary>
    ///系统通知
    /// </summary>
    System = (byte)'0',
    /// <summary>
    ///短信通知
    /// </summary>
    SMS = (byte)'1',
    /// <summary>
    ///邮件通知
    /// </summary>
    EMail = (byte)'2',
    /// <summary>
    ///人工通知
    /// </summary>
    Manual = (byte)'3',
}
