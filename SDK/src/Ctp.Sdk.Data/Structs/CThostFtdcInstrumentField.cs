using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///合约
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInstrumentField
{
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///合约名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 21)]
    public byte[] InstrumentName;
    //[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    //public string InstrumentName;
    /// <summary>
    /// 保留的无效字段(合约在交易所的代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve2;    //6.5.1以上
    /// <summary>
    /// 保留的无效字段(产品代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve3;    //6.5.1以上
    ///<summary>
    ///产品类型
    ///</summary>
    public ProductClassType ProductClass;
    ///<summary>
    ///交割年份
    ///</summary>
    public int DeliveryYear;
    ///<summary>
    ///交割月
    ///</summary>
    public int DeliveryMonth;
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
    ///合约数量乘数
    ///</summary>
    public int VolumeMultiple;
    ///<summary>
    ///最小变动价位
    ///</summary>
    public double PriceTick;
    ///<summary>
    ///创建日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CreateDate;
    ///<summary>
    ///上市日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string OpenDate;
    ///<summary>
    ///到期日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExpireDate;
    ///<summary>
    ///开始交割日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string StartDelivDate;
    ///<summary>
    ///结束交割日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string EndDelivDate;
    ///<summary>
    ///合约生命周期状态
    ///</summary>
    public InstLifePhaseType InstLifePhase;
    ///<summary>
    ///当前是否交易
    ///</summary>
    public int IsTrading;
    ///<summary>
    ///持仓类型
    ///</summary>
    public PositionTypeType PositionType;
    ///<summary>
    ///持仓日期类型
    ///</summary>
    public PositionDateTypeType PositionDateType;
    ///<summary>
    ///多头保证金率
    ///</summary>
    public double LongMarginRatio;
    ///<summary>
    ///空头保证金率
    ///</summary>
    public double ShortMarginRatio;
    ///<summary>
    ///是否使用大额单边保证金算法
    ///</summary>
    public MaxMarginSideAlgorithmType MaxMarginSideAlgorithm;
    /// <summary>
    /// 保留的无效字段(基础商品代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve4;    //6.5.1以上
    ///<summary>
    ///执行价
    ///</summary>
    public double StrikePrice;
    ///<summary>
    ///期权类型
    ///</summary>
    public OptionsTypeType OptionsType;
    ///<summary>
    ///合约基础商品乘数
    ///</summary>
    public double UnderlyingMultiple;
    ///<summary>
    ///组合类型
    ///</summary>
    public CombinationTypeType CombinationType;
    /// <summary>
    /// 合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;

    ///<summary>
    ///合约在交易所的代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ExchangeInstId;

    ///<summary>
    ///产品代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProductId;

    ///<summary>
    ///基础商品代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string UnderlyingInstrId;
}
