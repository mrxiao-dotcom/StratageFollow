namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个盈亏算法类型
/// </summary>
public enum AlgorithmType : byte
{
    /// <summary>
    ///浮盈浮亏都计算
    /// </summary>
    All = (byte)'1',
    /// <summary>
    ///浮盈不计，浮亏计
    /// </summary>
    OnlyLost = (byte)'2',
    /// <summary>
    ///浮盈计，浮亏不计
    /// </summary>
    OnlyGain = (byte)'3',
    /// <summary>
    ///浮盈浮亏都不计算
    /// </summary>
    None = (byte)'4',
}
