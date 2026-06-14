namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个风险等级类型
/// </summary>
public enum RiskLevelType : byte
{
    /// <summary>
    ///低风险客户
    /// </summary>
    Low = (byte)'1',
    /// <summary>
    ///普通客户
    /// </summary>
    Normal = (byte)'2',
    /// <summary>
    ///关注客户
    /// </summary>
    Focus = (byte)'3',
    /// <summary>
    ///风险客户
    /// </summary>
    Risk = (byte)'4',
}
