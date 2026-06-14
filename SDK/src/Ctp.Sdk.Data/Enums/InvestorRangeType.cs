namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个投资者范围类型
/// </summary>
public enum InvestorRangeType : byte
{
    /// <summary>
    /// 所有
    /// </summary>
    All = (byte)'1',
    /// <summary>
    /// 投资者组
    /// </summary>
    Group = (byte)'2',
    /// <summary>
    /// 单一投资者
    /// </summary>
    Single = (byte)'3'
}
