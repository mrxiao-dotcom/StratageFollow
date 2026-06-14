namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个行权偏移类型类型
/// </summary>
public enum StrikeOffsetTypeType : byte
{
    /// <summary>
    ///实值额
    /// </summary>
    RealValue = (byte)'1',
    /// <summary>
    ///盈利额
    /// </summary>
    ProfitValue = (byte)'2',
    /// <summary>
    ///实值比例
    /// </summary>
    RealRatio = (byte)'3',
    /// <summary>
    ///盈利比例
    /// </summary>
    ProfitRatio = (byte)'4',
}
