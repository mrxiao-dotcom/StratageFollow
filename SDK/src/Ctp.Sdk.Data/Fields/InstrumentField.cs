using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 合约
/// </summary>
public class InstrumentField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约名称
    /// </summary>
    public string InstrumentName { get; set; } = string.Empty;
    /// <summary>
    /// 产品类型
    /// </summary>
    public ProductClassType ProductClass { get; set; }
    /// <summary>
    /// 交割年份
    /// </summary>
    public int DeliveryYear { get; set; }
    /// <summary>
    /// 交割月
    /// </summary>
    public int DeliveryMonth { get; set; }
    /// <summary>
    /// 市价单最大下单量
    /// </summary>
    public int MaxMarketOrderVolume { get; set; }
    /// <summary>
    /// 市价单最小下单量
    /// </summary>
    public int MinMarketOrderVolume { get; set; }
    /// <summary>
    /// 限价单最大下单量
    /// </summary>
    public int MaxLimitOrderVolume { get; set; }
    /// <summary>
    /// 限价单最小下单量
    /// </summary>
    public int MinLimitOrderVolume { get; set; }
    /// <summary>
    /// 合约数量乘数
    /// </summary>
    public int VolumeMultiple { get; set; }
    /// <summary>
    /// 最小变动价位
    /// </summary>
    public double PriceTick { get; set; }
    /// <summary>
    /// 创建日
    /// </summary>
    public string CreateDate { get; set; } = string.Empty;
    /// <summary>
    /// 上市日
    /// </summary>
    public string OpenDate { get; set; } = string.Empty;
    /// <summary>
    /// 到期日
    /// </summary>
    public string ExpireDate { get; set; } = string.Empty;
    /// <summary>
    /// 开始交割日
    /// </summary>
    public string StartDelivDate { get; set; } = string.Empty;
    /// <summary>
    /// 结束交割日
    /// </summary>
    public string EndDelivDate { get; set; } = string.Empty;
    /// <summary>
    /// 合约生命周期状态
    /// </summary>
    public InstLifePhaseType InstLifePhase { get; set; }
    /// <summary>
    /// 当前是否交易
    /// </summary>
    public int IsTrading { get; set; }
    /// <summary>
    /// 持仓类型
    /// </summary>
    public PositionTypeType PositionType { get; set; }
    /// <summary>
    /// 持仓日期类型
    /// </summary>
    public PositionDateTypeType PositionDateType { get; set; }
    /// <summary>
    /// 多头保证金率
    /// </summary>
    public double LongMarginRatio { get; set; }
    /// <summary>
    /// 空头保证金率
    /// </summary>
    public double ShortMarginRatio { get; set; }
    /// <summary>
    /// 是否使用大额单边保证金算法
    /// </summary>
    public MaxMarginSideAlgorithmType MaxMarginSideAlgorithm { get; set; }
    /// <summary>
    /// 执行价
    /// </summary>
    public double StrikePrice { get; set; }
    /// <summary>
    /// 期权类型
    /// </summary>
    public OptionsTypeType OptionsType { get; set; }
    /// <summary>
    /// 合约基础商品乘数
    /// </summary>
    public double UnderlyingMultiple { get; set; }
    /// <summary>
    /// 组合类型
    /// </summary>
    public CombinationTypeType CombinationType { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 基础商品代码
    /// </summary>
    public string UnderlyingInstrId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public InstrumentField() { }

    /// <summary>
    /// 构造函数, 转换补全数据
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="instrument"></param>
    public InstrumentField(TradeVersion tradeVersion, CThostFtdcInstrumentField instrument)
    {
        ExchangeId = instrument.ExchangeId;
        InstrumentName = instrument.InstrumentName.BytesToString();
        ProductClass = instrument.ProductClass;
        DeliveryYear = instrument.DeliveryYear;
        DeliveryMonth = instrument.DeliveryMonth;
        MaxMarketOrderVolume = instrument.MaxMarketOrderVolume;
        MinMarketOrderVolume = instrument.MinMarketOrderVolume;
        MaxLimitOrderVolume = instrument.MaxLimitOrderVolume;
        MinLimitOrderVolume = instrument.MinLimitOrderVolume;
        VolumeMultiple = instrument.VolumeMultiple;
        PriceTick = instrument.PriceTick;
        CreateDate = instrument.CreateDate;
        OpenDate = instrument.OpenDate;
        ExpireDate = instrument.ExpireDate;
        StartDelivDate = instrument.StartDelivDate;
        EndDelivDate = instrument.EndDelivDate;
        InstLifePhase = instrument.InstLifePhase;
        IsTrading = instrument.IsTrading;
        PositionType = instrument.PositionType;
        PositionDateType = instrument.PositionDateType;
        LongMarginRatio = instrument.LongMarginRatio;
        ShortMarginRatio = instrument.ShortMarginRatio;
        MaxMarginSideAlgorithm = instrument.MaxMarginSideAlgorithm;
        StrikePrice = instrument.StrikePrice;
        OptionsType = instrument.OptionsType;
        UnderlyingMultiple = instrument.UnderlyingMultiple;
        CombinationType = instrument.CombinationType;
        InstrumentId = tradeVersion.PropertySelected(instrument.Reserve1, instrument.InstrumentId);
        ExchangeInstId = tradeVersion.PropertySelected(instrument.Reserve2, instrument.ExchangeInstId);
        ProductId = tradeVersion.PropertySelected(instrument.Reserve3, instrument.ProductId);
        UnderlyingInstrId = tradeVersion.PropertySelected(instrument.Reserve4, instrument.UnderlyingInstrId);
    }
}
