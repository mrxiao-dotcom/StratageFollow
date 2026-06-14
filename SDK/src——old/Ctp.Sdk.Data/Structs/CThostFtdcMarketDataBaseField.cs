using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///行情基础属性
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataBaseField
{
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///上次结算价
    ///</summary>
    public double PreSettlementPrice;
    ///<summary>
    ///昨收盘
    ///</summary>
    public double PreClosePrice;
    ///<summary>
    ///昨持仓量
    ///</summary>
    public double PreOpenInterest;
    ///<summary>
    ///昨虚实度
    ///</summary>
    public double PreDelta;
}
