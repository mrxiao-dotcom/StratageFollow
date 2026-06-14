using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///数据同步状态
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSyncStatusField
{
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///数据同步状态
    ///</summary>
    public DataSyncStatusType DataSyncStatus;
}
