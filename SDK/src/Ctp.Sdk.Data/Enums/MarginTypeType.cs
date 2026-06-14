namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个保证金类型类型
/// </summary>
public enum MarginTypeType : byte
{
    /// <summary>
    ///交易所保证金率
    /// </summary>
    ExchMarginRate = (byte)'0',
    /// <summary>
    ///投资者保证金率
    /// </summary>
    InstrMarginRate = (byte)'1',
    /// <summary>
    ///投资者交易保证金率
    /// </summary>
    InstrMarginRateTrade = (byte)'2',
}
