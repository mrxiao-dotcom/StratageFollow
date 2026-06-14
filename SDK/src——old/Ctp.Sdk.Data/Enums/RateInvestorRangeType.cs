namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投资者范围类型
/// </summary>
public enum RateInvestorRangeType : byte
{
    /// <summary>
    ///公司标准
    /// </summary>
    All = (byte)'1',
    /// <summary>
    ///模板
    /// </summary>
    Model = (byte)'2',
    /// <summary>
    ///单一投资者
    /// </summary>
    Single = (byte)'3',
}
