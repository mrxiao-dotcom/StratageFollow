namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个期现风险匹配方式类型
/// </summary>
public enum MatchTypeType : byte
{
    /// <summary>
    ///基点价值
    /// </summary>
    DV01 = (byte)'1',
    /// <summary>
    ///面值
    /// </summary>
    ParValue = (byte)'2',
}
