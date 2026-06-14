using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS产品组合信息
/// </summary>
public class RCAMSCombProductInfoField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 组合产品代码
    /// </summary>
    public string CombProductId { get; set; } = string.Empty;
    /// <summary>
    /// 产品群代码
    /// </summary>
    public string ProductGroupId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public RCAMSCombProductInfoField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcRCAMSCombProductInfoField结构体</param>
    public RCAMSCombProductInfoField(CThostFtdcRCAMSCombProductInfoField field)
    {
        TradingDay = field.TradingDay;
        ExchangeId = field.ExchangeId;
        ProductId = field.ProductId;
        CombProductId = field.CombProductId;
        ProductGroupId = field.ProductGroupId;
    }
}