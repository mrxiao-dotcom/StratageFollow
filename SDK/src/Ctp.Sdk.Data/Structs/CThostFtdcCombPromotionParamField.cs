using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 组合优惠比例
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcCombPromotionParamField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;

    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;

    ///<summary>
    /// 投机套保标志
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string CombHedgeFlag;

    /// <summary>
    /// 期权组合保证金比例
    /// </summary>
    public double Xparameter;
}
