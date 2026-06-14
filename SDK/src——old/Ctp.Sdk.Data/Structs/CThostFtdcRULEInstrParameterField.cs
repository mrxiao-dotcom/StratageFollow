using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RULE合约保证金参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRULEInstrParameterField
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
    /// 合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    /// <summary>
    /// 合约类型
    /// </summary>
    public InstrumentClassType InstrumentClass;
    /// <summary>
    /// 标准合约
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string StdInstrumentId;
    /// <summary>
    /// 投机买折算系数
    /// </summary>
    public double BSpecRatio;
    /// <summary>
    /// 投机卖折算系数
    /// </summary>
    public double SSpecRatio;
    /// <summary>
    /// 套保买折算系数
    /// </summary>
    public double BHedgeRatio;
    /// <summary>
    /// 套保卖折算系数
    /// </summary>
    public double SHedgeRatio;
    /// <summary>
    /// 买附加风险保证金
    /// </summary>
    public double BAddOnMargin;
    /// <summary>
    /// 卖附加风险保证金
    /// </summary>
    public double SAddOnMargin;
    /// <summary>
    /// 商品群号
    /// </summary>
    public int CommodityGroupId;
}
