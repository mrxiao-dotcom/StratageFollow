using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RCAMS空头期权风险调整参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRCAMSShortOptAdjustParamField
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
    /// 产品组合代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CombProductId;
    /// <summary>
    /// 投套标志
    /// </summary>
    public HedgeFlagType HedgeFlag;
    /// <summary>
    /// 空头期权风险调整标准
    /// </summary>
    public double AdjustValue;
}
