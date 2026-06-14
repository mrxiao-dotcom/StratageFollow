using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS品种内风险对冲参数
/// </summary>
public class RCAMSIntraParameterField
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
    /// 组合产品代码
    /// </summary>
    public string CombProductId { get; set; } = string.Empty;
    /// <summary>
    /// 品种内对冲比率
    /// </summary>
    public double HedgeRate { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public RCAMSIntraParameterField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcRCAMSIntraParameterField结构体</param>
    public RCAMSIntraParameterField(CThostFtdcRCAMSIntraParameterField field)
    {
        TradingDay = field.TradingDay;
        ExchangeId = field.ExchangeId;
        CombProductId = field.CombProductId;
        HedgeRate = field.HedgeRate;
    }
}