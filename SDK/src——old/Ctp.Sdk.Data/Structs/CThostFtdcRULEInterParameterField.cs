using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// RULE跨品种抵扣参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcRULEInterParameterField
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
    /// 优先级
    /// </summary>
    public int SpreadId;
    /// <summary>
    /// 品种间对锁仓费率折扣比例
    /// </summary>
    public double InterRate;
    /// <summary>
    /// 第一腿构成品种
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string Leg1ProdFamilyCode;
    /// <summary>
    /// 第二腿构成品种
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string Leg2ProdFamilyCode;
    /// <summary>
    /// 腿1比例系数
    /// </summary>
    public int Leg1PropFactor;
    /// <summary>
    /// 腿2比例系数
    /// </summary>
    public int Leg2PropFactor;
    /// <summary>
    /// 商品群号
    /// </summary>
    public int CommodityGroupId;
    /// <summary>
    /// 商品群名称
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string CommodityGroupName;
}
