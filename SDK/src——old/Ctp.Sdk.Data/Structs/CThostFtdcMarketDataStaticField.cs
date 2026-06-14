using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///行情静态属性
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataStaticField
{
    ///<summary>
    ///今开盘
    ///</summary>
    public double OpenPrice;
    ///<summary>
    ///最高价
    ///</summary>
    public double HighestPrice;
    ///<summary>
    ///最低价
    ///</summary>
    public double LowestPrice;
    ///<summary>
    ///今收盘
    ///</summary>
    public double ClosePrice;
    ///<summary>
    ///涨停板价
    ///</summary>
    public double UpperLimitPrice;
    ///<summary>
    ///跌停板价
    ///</summary>
    public double LowerLimitPrice;
    ///<summary>
    ///本次结算价
    ///</summary>
    public double SettlementPrice;
    ///<summary>
    ///今虚实度
    ///</summary>
    public double CurrDelta;
}
