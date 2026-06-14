using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RCAMS跨品种风险折抵参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRCAMSInterParameterField
{
    /// <summary>
    /// 交易日
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 商品群代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ProductGroupId;
    /// <summary>
    /// 优先级
    /// </summary>
    public int Priority;
    /// <summary>
    /// 折抵率
    /// </summary>
    public double CreditRate;
    /// <summary>
    /// 产品组合代码1
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CombProduct1;
    /// <summary>
    /// 产品组合代码2
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string CombProduct2;
}
