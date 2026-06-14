using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///合约保证金率
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInstrumentMarginRateField
{
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///投资者范围
    ///</summary>
    public InvestorRangeType InvestorRange;
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    ///<summary>
    ///投机套保标志
    ///</summary>
    public HedgeFlagType HedgeFlag;
    ///<summary>
    ///多头保证金率
    ///</summary>
    public double LongMarginRatioByMoney;
    ///<summary>
    ///多头保证金费
    ///</summary>
    public double LongMarginRatioByVolume;
    ///<summary>
    ///空头保证金率
    ///</summary>
    public double ShortMarginRatioByMoney;
    ///<summary>
    ///空头保证金费
    ///</summary>
    public double ShortMarginRatioByVolume;
    ///<summary>
    ///是否相对交易所收取
    ///</summary>
    public int IsRelative;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
