using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS跨品种风险折抵参数
/// </summary>
public class RCAMSInterParameterField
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
    /// 产品群代码
    /// </summary>
    public string ProductGroupId { get; set; } = string.Empty;
    /// <summary>
    /// 优先级
    /// </summary>
    public int Priority { get; set; }
    /// <summary>
    /// 折抵率
    /// </summary>
    public double CreditRate { get; set; }
    /// <summary>
    /// 产品组合代码1
    /// </summary>
    public string CombProduct1 { get; set; } = string.Empty;
    /// <summary>
    /// 产品组合代码2
    /// </summary>
    public string CombProduct2 { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public RCAMSInterParameterField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcRCAMSInterParameterField结构体</param>
    public RCAMSInterParameterField(CThostFtdcRCAMSInterParameterField field)
    {
        TradingDay = field.TradingDay;
        ExchangeId = field.ExchangeId;
        ProductGroupId = field.ProductGroupId;
        Priority = field.Priority;
        CreditRate = field.CreditRate;
        CombProduct1 = field.CombProduct1;
        CombProduct2 = field.CombProduct2;
    }
}