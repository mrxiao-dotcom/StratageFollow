namespace Ctp.Sdk.Data.Enums;

/// <summary>
/// 一个组合类型类型
/// </summary>
public enum DceCombinationTypeType : byte
{
    /// <summary>
    ///期货对锁组合
    /// </summary>
    SPL = (byte)'0',
    /// <summary>
    ///期权对锁组合
    /// </summary>
    OPL = (byte)'1',
    /// <summary>
    ///期货跨期组合
    /// </summary>
    SP = (byte)'2',
    /// <summary>
    ///期货跨品种组合
    /// </summary>
    SPC = (byte)'3',
    /// <summary>
    ///买入期权垂直价差组合
    /// </summary>
    BLS = (byte)'4',
    /// <summary>
    ///卖出期权垂直价差组合
    /// </summary>
    BES = (byte)'5',
    /// <summary>
    ///期权日历价差组合
    /// </summary>
    CAS = (byte)'6',
    /// <summary>
    ///期权跨式组合
    /// </summary>
    STD = (byte)'7',
    /// <summary>
    ///期权宽跨式组合
    /// </summary>
    STG = (byte)'8',
    /// <summary>
    ///买入期货期权组合
    /// </summary>
    BFO = (byte)'9',
    /// <summary>
    ///卖出期货期权组合
    /// </summary>
    SFO = (byte)'a',
}
