namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个成交类型类型
/// </summary>
public enum TradeTypeType : byte
{
    /// <summary>
    /// 组合持仓拆分为单一持仓,初始化不应包含该类型的持仓
    /// </summary>
    SplitCombination = (byte)'#',
    /// <summary>
    /// 普通成交
    /// </summary>
    Common = (byte)'0',
    /// <summary>
    /// 期权执行
    /// </summary>
    OptionsExecution = (byte)'1',
    /// <summary>
    /// OTC成交
    /// </summary>
    OTC = (byte)'2',
    /// <summary>
    /// 期转现衍生成交
    /// </summary>
    EFPDerived = (byte)'3',
    /// <summary>
    /// 组合衍生成交
    /// </summary>
    CombinationDerived = (byte)'4',
    /// <summary>
    /// 大宗交易成交
    /// </summary>
    BlockTrade = (byte)'5',
}
