using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPMM产品参数
/// </summary>
public class SPMMProductParamField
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
    /// 商品组代码
    /// </summary>
    public string CommodityId { get; set; } = string.Empty;
    /// <summary>
    /// 商品群代码
    /// </summary>
    public string CommodityGroupId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public SPMMProductParamField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcSPMMProductParamField结构体</param>
    public SPMMProductParamField(CThostFtdcSPMMProductParamField field)
    {
        ExchangeId = field.ExchangeId;
        ProductId = field.ProductId;
        CommodityId = field.CommodityId;
        CommodityGroupId = field.CommodityGroupId;
    }
}