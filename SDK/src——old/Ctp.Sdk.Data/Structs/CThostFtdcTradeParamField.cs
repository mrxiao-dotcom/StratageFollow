using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTradeParamField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///参数代码
    ///</summary>
    public TradeParamIdType TradeParamId;
    ///<summary>
    ///参数代码值
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
    public string TradeParamValue;
    ///<summary>
    ///备注
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 161)]
    public string Memo;
}
