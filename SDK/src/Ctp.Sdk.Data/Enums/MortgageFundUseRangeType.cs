namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个货币质押资金可用范围类型
/// </summary>
public enum MortgageFundUseRangeType : byte
{
    /// <summary>
    ///不能使用
    /// </summary>
    None = (byte)'0',
    /// <summary>
    ///用于保证金
    /// </summary>
    Margin = (byte)'1',
    /// <summary>
    ///用于手续费、盈亏、保证金
    /// </summary>
    All = (byte)'2',
    /// <summary>
    ///人民币方案3
    /// </summary>
    CNY3 = (byte)'3',
}
