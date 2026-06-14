using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// SPBM期货合约保证金参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSPBMFutureParameterField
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
    /// 品种代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProdFamilyCode;
    /// <summary>
    /// 期货合约因子
    /// </summary>
    public int Cvf;
    /// <summary>
    /// 阶段标识
    /// </summary>
    public TimeRangeType TimeRange;
    /// <summary>
    /// 品种保证金标准
    /// </summary>
    public double MarginRate;
    /// <summary>
    /// 期货合约内部对锁仓费率折扣比例
    /// </summary>
    public double LockRateX;
    /// <summary>
    /// 提高保证金标准
    /// </summary>
    public double AddOnRate;
    /// <summary>
    /// 昨结算价
    /// </summary>
    public double PreSettlementPrice;
}
