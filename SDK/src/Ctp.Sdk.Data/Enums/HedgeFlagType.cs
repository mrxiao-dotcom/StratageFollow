namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// TFtdcHedgeFlagType是一个投机套保标志类型
/// </summary>
public enum HedgeFlagType : byte
{
    /// <summary>
    /// 投机
    /// </summary>
    Speculation = (byte)'1',
    /// <summary>
    /// 套利
    /// </summary>
    Arbitrage = (byte)'2',
    /// <summary>
    /// 套保
    /// </summary>
    Hedge = (byte)'3',
    /// <summary>
    /// 做市商
    /// </summary>
    MarketMaker = (byte)'5',
    /// <summary>
    /// 第一腿投机第二腿套保 大商所专用
    /// </summary>
    SpecHedge = (byte)'6',
    /// <summary>
    /// 第一腿套保第二腿投机  大商所专用
    /// </summary>
    HedgeSpec = (byte)'7'
}
