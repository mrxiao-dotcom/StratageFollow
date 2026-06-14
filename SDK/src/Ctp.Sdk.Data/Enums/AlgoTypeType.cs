namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个算法类型类型
/// </summary>
public enum AlgoTypeType : byte
{
    /// <summary>
    ///持仓处理算法
    /// </summary>
    HandlePositionAlgo = (byte)'1',
    /// <summary>
    ///寻找保证金率算法
    /// </summary>
    FindMarginRateAlgo = (byte)'2',
}
