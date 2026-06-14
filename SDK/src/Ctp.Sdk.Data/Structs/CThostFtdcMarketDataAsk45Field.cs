using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///行情申卖四、五属性
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataAsk45Field
{
    ///<summary>
    ///申卖价四
    ///</summary>
    public double AskPrice4;
    ///<summary>
    ///申卖量四
    ///</summary>
    public int AskVolume4;
    ///<summary>
    ///申卖价五
    ///</summary>
    public double AskPrice5;
    ///<summary>
    ///申卖量五
    ///</summary>
    public int AskVolume5;
}
