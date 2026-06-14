using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RULE品种内对锁仓折扣参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRULEIntraParameterField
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
    /// 品种代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProdFamilyCode;
    /// <summary>
    /// 标准合约
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string StdInstrumentId;
    /// <summary>
    /// 标准合约保证金
    /// </summary>
    public double StdInstrMargin;
    /// <summary>
    /// 一般月份合约组合保证金系数
    /// </summary>
    public double UsualIntraRate;
    /// <summary>
    /// 临近交割合约组合保证金系数
    /// </summary>
    public double DeliveryIntraRate;
}
