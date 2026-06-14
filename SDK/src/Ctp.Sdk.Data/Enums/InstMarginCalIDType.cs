namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个SPMM合约保证金算法类型
/// </summary>
public enum InstMarginCalIDType : byte
{
    /// <summary>
    /// 标准算法收取双边
    /// </summary>
    BothSide = (byte)'1',
    /// <summary>
    /// 单向大边
    /// </summary>
    MMSA = (byte)'2',
    /// <summary>
    /// 新组保SPMM
    /// </summary>
    ISPMM = (byte)'3'
}
