using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询交易所状态
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryExchangeSequenceField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
}
