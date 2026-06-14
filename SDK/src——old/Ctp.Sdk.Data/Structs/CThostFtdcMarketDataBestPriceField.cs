using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///行情最优价属性
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataBestPriceField
{
    ///<summary>
    ///申买价一
    ///</summary>
    public double BidPrice1;
    ///<summary>
    ///申买量一
    ///</summary>
    public int BidVolume1;
    ///<summary>
    ///申卖价一
    ///</summary>
    public double AskPrice1;
    ///<summary>
    ///申卖量一
    ///</summary>
    public int AskVolume1;
}
