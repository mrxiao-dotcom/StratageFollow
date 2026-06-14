using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///当前期权合约保证金调整系数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcOptionInstrMarginAdjustField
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
    ///投机空头保证金调整系数
    ///</summary>
    public double SShortMarginRatioByMoney;
    ///<summary>
    ///投机空头保证金调整系数
    ///</summary>
    public double SShortMarginRatioByVolume;
    ///<summary>
    ///保值空头保证金调整系数
    ///</summary>
    public double HShortMarginRatioByMoney;
    ///<summary>
    ///保值空头保证金调整系数
    ///</summary>
    public double HShortMarginRatioByVolume;
    ///<summary>
    ///套利空头保证金调整系数
    ///</summary>
    public double AShortMarginRatioByMoney;
    ///<summary>
    ///套利空头保证金调整系数
    ///</summary>
    public double AShortMarginRatioByVolume;
    ///<summary>
    ///是否跟随交易所收取
    ///</summary>
    public int IsRelative;
    ///<summary>
    ///做市商空头保证金调整系数
    ///</summary>
    public double MShortMarginRatioByMoney;
    ///<summary>
    ///做市商空头保证金调整系数
    ///</summary>
    public double MShortMarginRatioByVolume;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
