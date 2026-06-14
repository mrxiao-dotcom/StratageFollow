namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个查询范围类型
/// </summary>
public enum QueryInvestorRangeType : byte
{
    /// <summary>
    ///所有
    /// </summary>
    All = (byte)'1',
    /// <summary>
    ///查询分类
    /// </summary>
    Group = (byte)'2',
    /// <summary>
    ///单一投资者
    /// </summary>
    Single = (byte)'3',
}
