using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// SPBM附加跨品种抵扣参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSPBMAddOnInterParameterField
{
    /// <summary>
    /// 交易日
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 优先级
    /// </summary>
    public int SpreadId;
    /// <summary>
    /// 品种间对锁仓附加费率折扣比例
    /// </summary>
    public double AddOnInterRateZ2;
    /// <summary>
    /// 第一腿构成品种
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string Leg1ProdFamilyCode;
    /// <summary>
    /// 第二腿构成品种
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string Leg2ProdFamilyCode;
}
