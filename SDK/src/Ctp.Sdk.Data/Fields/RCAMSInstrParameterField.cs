using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS合约风险对冲参数
/// </summary>
public class RCAMSInstrParameterField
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
    /// 合约风险对冲比率
    /// </summary>
    public double HedgeRate { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public RCAMSInstrParameterField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcRCAMSInstrParameterField结构体</param>
    public RCAMSInstrParameterField(CThostFtdcRCAMSInstrParameterField field)
    {
        TradingDay = field.TradingDay;
        ExchangeId = field.ExchangeId;
        ProductId = field.ProductId;
        HedgeRate = field.HedgeRate;
    }
}