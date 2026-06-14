using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询组合合约分腿
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQrySyncStatusField
{
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
}
