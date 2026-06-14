using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者品种/跨品种保证金产品组
/// </summary>
public class ProductGroupField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 产品组代码
    /// </summary>
    public string ProductGroupId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public ProductGroupField()
    {
    }

    /// <summary>
    /// 从CThostFtdcProductGroupField创建ProductGroupField
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="productGroup">CThostFtdcProductGroupField</param>
    public ProductGroupField(TradeVersion tradeVersion, CThostFtdcProductGroupField productGroup)
    {
        ExchangeId = productGroup.ExchangeId;
        ProductId = tradeVersion.PropertySelected(productGroup.Reserve1, productGroup.ProductId);
        ProductGroupId = tradeVersion.PropertySelected(productGroup.Reserve2, productGroup.ProductGroupId);
    }
}
