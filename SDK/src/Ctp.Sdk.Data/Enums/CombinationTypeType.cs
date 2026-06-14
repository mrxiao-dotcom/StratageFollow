namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个组合类型类型
/// </summary>
public enum CombinationTypeType : byte
{
    /// <summary>
    ///期货组合
    /// </summary>
    Future = (byte)'0',
    /// <summary>
    ///垂直价差BUL
    /// </summary>
    BUL = (byte)'1',
    /// <summary>
    ///垂直价差BER
    /// </summary>
    BER = (byte)'2',
    /// <summary>
    ///跨式组合
    /// </summary>
    STD = (byte)'3',
    /// <summary>
    ///宽跨式组合
    /// </summary>
    STG = (byte)'4',
    /// <summary>
    ///备兑组合
    /// </summary>
    PRT = (byte)'5',
    /// <summary>
    ///时间价差组合
    /// </summary>
    CLD = (byte)'6',
    /// <summary>
    /// 期权对锁组合
    /// </summary>
    OPL = (byte)'7',
    /// <summary>
    /// 买备兑组合
    /// </summary>
    BFO = (byte)'8',
    /// <summary>
    /// 买入期权垂直价差组合
    /// </summary>
    BLS = (byte)'9',
    /// <summary>
    /// 卖出期权垂直价差组合
    /// </summary>
    BES = (byte)'a',
}
