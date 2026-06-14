using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易所
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcExchangeField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///交易所名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 61)]
    public string ExchangeName;
    ///<summary>
    ///交易所属性
    ///</summary>
    public ExchangePropertyType ExchangeProperty;
}
