namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个冲突保证金率类型类型
/// </summary>
public enum MarginRateTypeType : byte
{
    /// <summary>
    ///交易所保证金率
    /// </summary>
    Exchange = (byte)'1',
    /// <summary>
    ///投资者保证金率
    /// </summary>
    Investor = (byte)'2',
    /// <summary>
    ///投资者交易保证金率
    /// </summary>
    InvestorTrade = (byte)'3',
}
