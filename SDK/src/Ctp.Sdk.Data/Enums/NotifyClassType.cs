namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个风险通知类型类型
/// </summary>
public enum NotifyClassType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    NOERROR = (byte)'0',
    /// <summary>
    ///警示
    /// </summary>
    Warn = (byte)'1',
    /// <summary>
    ///追保
    /// </summary>
    Call = (byte)'2',
    /// <summary>
    ///强平
    /// </summary>
    Force = (byte)'3',
    /// <summary>
    ///穿仓
    /// </summary>
    CHUANCANG = (byte)'4',
    /// <summary>
    ///异常
    /// </summary>
    Exception = (byte)'5',
}
