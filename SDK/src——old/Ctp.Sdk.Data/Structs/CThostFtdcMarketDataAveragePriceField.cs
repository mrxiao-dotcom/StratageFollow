using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///成交均价
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataAveragePriceField
{
    ///<summary>
    ///当日均价
    ///</summary>
    public double AveragePrice;
}
