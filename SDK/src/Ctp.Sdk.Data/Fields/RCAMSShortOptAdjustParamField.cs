using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS空头期权风险调整参数
/// </summary>
public class RCAMSShortOptAdjustParamField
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
    /// 投套标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 空头期权风险调整标准
    /// </summary>
    public double AdjustValue { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public RCAMSShortOptAdjustParamField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcRCAMSShortOptAdjustParamField结构体</param>
    public RCAMSShortOptAdjustParamField(CThostFtdcRCAMSShortOptAdjustParamField field)
    {
        TradingDay = field.TradingDay;
        ExchangeId = field.ExchangeId;
        CombProductId = field.CombProductId;
        HedgeFlag = field.HedgeFlag;
        AdjustValue = field.AdjustValue;
    }
}