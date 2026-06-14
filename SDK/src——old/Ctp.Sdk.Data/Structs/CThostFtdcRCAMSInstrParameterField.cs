using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RCAMS同合约风险对冲参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRCAMSInstrParameterField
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
    /// 产品代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ProductId;

    /// <summary>
    /// 同合约风险对冲比率
    /// </summary>
	public double HedgeRate;
}
