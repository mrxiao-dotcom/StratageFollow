namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个是否包含平仓盈利类型
/// </summary>
public enum IncludeCloseProfitType : byte
{
    /// <summary>
    ///包含平仓盈利
    /// </summary>
    Include = (byte)'0',
    /// <summary>
    ///不包含平仓盈利
    /// </summary>
    NotInclude = (byte)'2',
}
