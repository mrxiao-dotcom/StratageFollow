using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///汇率
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcExchangeRateField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///源币种
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string FromCurrencyId;
    ///<summary>
    ///源币种单位数量
    ///</summary>
    public double FromCurrencyUnit;
    ///<summary>
    ///目标币种
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string ToCurrencyId;
    ///<summary>
    ///汇率
    ///</summary>
    public double ExchangeRate;
}
