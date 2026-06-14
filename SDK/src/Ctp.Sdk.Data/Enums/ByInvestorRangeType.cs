namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投资者范围统计方式类型
/// </summary>
public enum ByInvestorRangeType : byte
{
    /// <summary>
    ///属性统计
    /// </summary>
    Property = (byte)'1',
    /// <summary>
    ///统计所有
    /// </summary>
    All = (byte)'2',
}
