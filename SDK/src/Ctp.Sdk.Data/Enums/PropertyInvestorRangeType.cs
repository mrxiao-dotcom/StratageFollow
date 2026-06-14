namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投资者范围类型
/// </summary>
public enum PropertyInvestorRangeType : byte
{
    /// <summary>
    ///所有
    /// </summary>
    All = (byte)'1',
    /// <summary>
    ///投资者属性
    /// </summary>
    Property = (byte)'2',
    /// <summary>
    ///单一投资者
    /// </summary>
    Single = (byte)'3',
}
