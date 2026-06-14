namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个权益算法类型
/// </summary>
public enum BalanceAlgorithmType : byte
{
    /// <summary>
    ///不计算期权市值盈亏
    /// </summary>
    Default = (byte)'1',
    /// <summary>
    ///计算期权市值亏损
    /// </summary>
    IncludeOptValLost = (byte)'2',
}
