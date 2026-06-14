using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RULE合约保证金参数
/// </summary>
public class RULEInstrParameterField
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
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 合约类型
    /// </summary>
    public InstrumentClassType InstrumentClass { get; set; }
    /// <summary>
    /// 标准合约
    /// </summary>
    public string StdInstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 投机买折算系数
    /// </summary>
    public double BSpecRatio { get; set; }
    /// <summary>
    /// 投机卖折算系数
    /// </summary>
    public double SSpecRatio { get; set; }
    /// <summary>
    /// 套保买折算系数
    /// </summary>
    public double BHedgeRatio { get; set; }
    /// <summary>
    /// 套保卖折算系数
    /// </summary>
    public double SHedgeRatio { get; set; }
    /// <summary>
    /// 买附加风险保证金
    /// </summary>
    public double BAddOnMargin { get; set; }
    /// <summary>
    /// 卖附加风险保证金
    /// </summary>
    public double SAddOnMargin { get; set; }
    /// <summary>
    /// 商品群号
    /// </summary>
    public int CommodityGroupId { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public RULEInstrParameterField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcRULEInstrParameterField结构体</param>
    public RULEInstrParameterField(CThostFtdcRULEInstrParameterField field)
    {
        TradingDay = field.TradingDay;
        ExchangeId = field.ExchangeId;
        InstrumentId = field.InstrumentId;
        InstrumentClass = field.InstrumentClass;
        StdInstrumentId = field.StdInstrumentId;
        BSpecRatio = field.BSpecRatio;
        SSpecRatio = field.SSpecRatio;
        BHedgeRatio = field.BHedgeRatio;
        SHedgeRatio = field.SHedgeRatio;
        BAddOnMargin = field.BAddOnMargin;
        SAddOnMargin = field.SAddOnMargin;
        CommodityGroupId = field.CommodityGroupId;
    }
}