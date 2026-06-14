using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///结算引用
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSettlementRefField
{
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///结算编号
    ///</summary>
    public int SettlementId;
}
