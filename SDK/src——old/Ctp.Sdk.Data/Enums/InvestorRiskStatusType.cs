namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投资者风险状态类型
/// </summary>
public enum InvestorRiskStatusType : byte
{
    /// <summary>
    ///正常
    /// </summary>
    Normal = (byte)'1',
    /// <summary>
    ///警告
    /// </summary>
    Warn = (byte)'2',
    /// <summary>
    ///追保
    /// </summary>
    Call = (byte)'3',
    /// <summary>
    ///强平
    /// </summary>
    Force = (byte)'4',
    /// <summary>
    ///异常
    /// </summary>
    Exception = (byte)'5',
}
