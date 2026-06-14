using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///产品
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcProductField
{
    /// <summary>
    /// 保留的无效字段(产品代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///产品名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 21)]
    public byte[] ProductName;
    //[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    //public string ProductName;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///产品类型
    ///</summary>
    public ProductClassType ProductClass;
    ///<summary>
    ///合约数量乘数
    ///</summary>
    public int VolumeMultiple;
    ///<summary>
    ///最小变动价位
    ///</summary>
    public double PriceTick;
    ///<summary>
    ///市价单最大下单量
    ///</summary>
    public int MaxMarketOrderVolume;
    ///<summary>
    ///市价单最小下单量
    ///</summary>
    public int MinMarketOrderVolume;
    ///<summary>
    ///限价单最大下单量
    ///</summary>
    public int MaxLimitOrderVolume;
    ///<summary>
    ///限价单最小下单量
    ///</summary>
    public int MinLimitOrderVolume;
    ///<summary>
    ///持仓类型
    ///</summary>
    public PositionTypeType PositionType;
    ///<summary>
    ///持仓日期类型
    ///</summary>
    public PositionDateTypeType PositionDateType;
    ///<summary>
    ///平仓处理类型
    ///</summary>
    public CloseDealTypeType CloseDealType;
    ///<summary>
    ///交易币种类型
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string TradeCurrencyId;
    ///<summary>
    ///质押资金可用范围
    ///</summary>
    public MortgageFundUseRangeType MortgageFundUseRange;
    /// <summary>
    /// 保留的无效字段(交易所产品代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve2;    //6.5.1以上
    ///<summary>
    ///合约基础商品乘数
    ///</summary>
    public double UnderlyingMultiple;
    ///<summary>
    ///产品代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProductId;
    ///<summary>
    ///交易所产品代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ExchangeProductId;
    /// <summary>
    /// 开仓量限制粒度
    /// </summary>
	public OpenLimitControlLevelType OpenLimitControlLevel;
    /// <summary>
    /// 报单频率控制粒度
    /// </summary>
    public OrderFreqControlLevelType OrderFreqControlLevel;
}
