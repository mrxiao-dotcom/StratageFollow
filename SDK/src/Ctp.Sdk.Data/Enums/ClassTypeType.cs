namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 合约分类方式类型
/// </summary>
public enum ClassTypeType : byte
{
    /// <summary>
    ///所有合约
    /// </summary>
    ALL = (byte)'0',
    /// <summary>
    /// 期货、即期、期转现、Tas、金属指数合约
    /// </summary>
    FUTURE = (byte)'1',
    /// <summary>
    /// 期货、现货期权合约
    /// </summary>
    OPTION = (byte)'2',
    /// <summary>
    /// 组合合约
    /// </summary>
    COMB = (byte)'3',
}
