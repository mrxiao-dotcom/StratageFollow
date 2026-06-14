using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///产品报价汇率
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcProductExchRateField
{
    /// <summary>
    /// 保留的无效字段(产品代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///报价币种类型
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string QuoteCurrencyId;
    ///<summary>
    ///汇率
    ///</summary>
    public double ExchangeRate;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///产品代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProductId;
}
