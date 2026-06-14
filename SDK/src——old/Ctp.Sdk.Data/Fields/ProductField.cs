using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 产品
/// </summary>
public class ProductField
{
    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 产品类型
    /// </summary>
    public ProductClassType ProductClass { get; set; }
    /// <summary>
    /// 合约数量乘数
    /// </summary>
    public int VolumeMultiple { get; set; }
    /// <summary>
    /// 最小变动价位
    /// </summary>
    public double PriceTick { get; set; }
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
    /// 持仓类型
    /// </summary>
    public PositionTypeType PositionType { get; set; }
    /// <summary>
    /// 持仓日期类型
    /// </summary>
    public PositionDateTypeType PositionDateType { get; set; }
    /// <summary>
    /// 平仓处理类型
    /// </summary>
    public CloseDealTypeType CloseDealType { get; set; }
    /// <summary>
    /// 交易币种类型
    /// </summary>
    public string TradeCurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 质押资金可用范围
    /// </summary>
    public MortgageFundUseRangeType MortgageFundUseRange { get; set; }
    /// <summary>
    /// 合约基础商品乘数
    /// </summary>
    public double UnderlyingMultiple { get; set; }
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所产品代码
    /// </summary>
    public string ExchangeProductId { get; set; } = string.Empty;
    /// <summary>
    /// 开仓量限制粒度
    /// </summary>
    public OpenLimitControlLevelType OpenLimitControlLevel { get; set; }
    /// <summary>
    /// 报单频率控制粒度
    /// </summary>
    public OrderFreqControlLevelType OrderFreqControlLevel { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public ProductField() { }

    /// <summary>
    /// 构造函数，转换补全数据
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="product">产品信息</param>
    public ProductField(TradeVersion tradeVersion, CThostFtdcProductField product)
    {
        ProductName = product.ProductName.BytesToString();
        ExchangeId = product.ExchangeId;
        ProductClass = product.ProductClass;
        VolumeMultiple = product.VolumeMultiple;
        PriceTick = product.PriceTick;
        MaxMarketOrderVolume = product.MaxMarketOrderVolume;
        MinMarketOrderVolume = product.MinMarketOrderVolume;
        MaxLimitOrderVolume = product.MaxLimitOrderVolume;
        MinLimitOrderVolume = product.MinLimitOrderVolume;
        PositionType = product.PositionType;
        PositionDateType = product.PositionDateType;
        CloseDealType = product.CloseDealType;
        TradeCurrencyId = product.TradeCurrencyId;
        MortgageFundUseRange = product.MortgageFundUseRange;
        UnderlyingMultiple = product.UnderlyingMultiple;
        ProductId = tradeVersion.PropertySelected(product.Reserve1, product.ProductId);
        ExchangeProductId = tradeVersion.PropertySelected(product.Reserve2, product.ExchangeProductId);
        OpenLimitControlLevel = product.OpenLimitControlLevel;
        OrderFreqControlLevel = product.OrderFreqControlLevel;
    }
}
