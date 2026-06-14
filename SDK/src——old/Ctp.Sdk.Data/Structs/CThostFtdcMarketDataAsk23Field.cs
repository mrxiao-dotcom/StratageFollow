using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///行情申卖二、三属性
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataAsk23Field
{
    ///<summary>
    ///申卖价二
    ///</summary>
    public double AskPrice2;
    ///<summary>
    ///申卖量二
    ///</summary>
    public int AskVolume2;
    ///<summary>
    ///申卖价三
    ///</summary>
    public double AskPrice3;
    ///<summary>
    ///申卖量三
    ///</summary>
    public int AskVolume3;
}
