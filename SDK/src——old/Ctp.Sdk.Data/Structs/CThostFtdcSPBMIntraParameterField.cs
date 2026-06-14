using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// SPBM品种内对锁仓折扣参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSPBMIntraParameterField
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
    /// 品种内合约间对锁仓费率折扣比例
    /// </summary>
	public double IntraRateY;
}
