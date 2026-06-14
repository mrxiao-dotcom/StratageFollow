using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 产品报价汇率
/// </summary>
public class ProductExchRateField
{
    /// <summary>
    /// 报价币种类型
    /// </summary>
    public string QuoteCurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 汇率
    /// </summary>
    public double ExchangeRate { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public ProductExchRateField()
    {
    }
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field"></param>
    public ProductExchRateField(TradeVersion tradeVersion, CThostFtdcProductExchRateField field)
    {
        QuoteCurrencyId = field.QuoteCurrencyId;
        ExchangeRate = field.ExchangeRate;
        ExchangeId = field.ExchangeId;
        ProductId = tradeVersion.PropertySelected(field.Reserve1, field.ProductId);
    }
}
