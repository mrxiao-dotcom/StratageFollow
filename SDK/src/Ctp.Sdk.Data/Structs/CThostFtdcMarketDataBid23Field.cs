using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///行情申买二、三属性
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataBid23Field
{
    ///<summary>
    ///申买价二
    ///</summary>
    public double BidPrice2;
    ///<summary>
    ///申买量二
    ///</summary>
    public int BidVolume2;
    ///<summary>
    ///申买价三
    ///</summary>
    public double BidPrice3;
    ///<summary>
    ///申买量三
    ///</summary>
    public int BidVolume3;
}
