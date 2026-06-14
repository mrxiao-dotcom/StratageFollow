using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// 同步SPBM参数结束
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSyncSPBMParameterEndField
{
    /// <summary>
    /// 交易日
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
}
