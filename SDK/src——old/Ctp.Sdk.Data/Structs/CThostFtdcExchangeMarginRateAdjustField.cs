using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易所保证金率调整
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcExchangeMarginRateAdjustField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///投机套保标志
    ///</summary>
    public HedgeFlagType HedgeFlag;
    ///<summary>
    ///跟随交易所投资者多头保证金率
    ///</summary>
    public double LongMarginRatioByMoney;
    ///<summary>
    ///跟随交易所投资者多头保证金费
    ///</summary>
    public double LongMarginRatioByVolume;
    ///<summary>
    ///跟随交易所投资者空头保证金率
    ///</summary>
    public double ShortMarginRatioByMoney;
    ///<summary>
    ///跟随交易所投资者空头保证金费
    ///</summary>
    public double ShortMarginRatioByVolume;
    ///<summary>
    ///交易所多头保证金率
    ///</summary>
    public double ExchLongMarginRatioByMoney;
    ///<summary>
    ///交易所多头保证金费
    ///</summary>
    public double ExchLongMarginRatioByVolume;
    ///<summary>
    ///交易所空头保证金率
    ///</summary>
    public double ExchShortMarginRatioByMoney;
    ///<summary>
    ///交易所空头保证金费
    ///</summary>
    public double ExchShortMarginRatioByVolume;
    ///<summary>
    ///不跟随交易所投资者多头保证金率
    ///</summary>
    public double NoLongMarginRatioByMoney;
    ///<summary>
    ///不跟随交易所投资者多头保证金费
    ///</summary>
    public double NoLongMarginRatioByVolume;
    ///<summary>
    ///不跟随交易所投资者空头保证金率
    ///</summary>
    public double NoShortMarginRatioByMoney;
    ///<summary>
    ///不跟随交易所投资者空头保证金费
    ///</summary>
    public double NoShortMarginRatioByVolume;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
