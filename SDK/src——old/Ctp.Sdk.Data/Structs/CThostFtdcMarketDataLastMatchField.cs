using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///行情最新成交属性
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcMarketDataLastMatchField
{
    ///<summary>
    ///最新价
    ///</summary>
    public double LastPrice;
    ///<summary>
    ///数量
    ///</summary>
    public int Volume;
    ///<summary>
    ///成交金额
    ///</summary>
    public double Turnover;
    ///<summary>
    ///持仓量
    ///</summary>
    public double OpenInterest;
}
