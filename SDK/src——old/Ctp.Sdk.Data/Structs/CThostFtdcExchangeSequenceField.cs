using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易所状态
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcExchangeSequenceField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///序号
    ///</summary>
    public int SequenceNo;
    ///<summary>
    ///合约交易状态
    ///</summary>
    public InstrumentStatusType MarketStatus;
}
