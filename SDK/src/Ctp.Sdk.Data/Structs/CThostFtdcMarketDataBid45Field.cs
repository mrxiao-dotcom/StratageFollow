using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///行情申买四、五属性
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataBid45Field
{
    ///<summary>
    ///申买价四
    ///</summary>
    public double BidPrice4;
    ///<summary>
    ///申买量四
    ///</summary>
    public int BidVolume4;
    ///<summary>
    ///申买价五
    ///</summary>
    public double BidPrice5;
    ///<summary>
    ///申买量五
    ///</summary>
    public int BidVolume5;
}
