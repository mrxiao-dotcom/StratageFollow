namespace Ctp.Sdk.Data.Enums;
/// <summary>
/// 一个期货合约阶段标识类型
/// </summary>
public enum TimeRangeType : byte
{
    /// <summary>
    /// 一般月份
    /// </summary>
    USUAL = (byte)'1',
    /// <summary>
    /// 交割月前一个月上半月
    /// </summary>
    FNSP = (byte)'1',
    /// <summary>
    /// 交割月前一个月下半月
    /// </summary>
    BNSP = (byte)'1',
    /// <summary>
    /// 交割月份
    /// </summary>
    SPOT = (byte)'1',
}
