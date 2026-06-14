using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RULE品种内对锁仓折扣参数
/// </summary>
public class RULEIntraParameterField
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
    /// 品种代码
    /// </summary>
    public string ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 标准合约
    /// </summary>
    public string StdInstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 标准合约保证金
    /// </summary>
    public double StdInstrMargin { get; set; }
    /// <summary>
    /// 一般月份合约组合保证金系数
    /// </summary>
    public double UsualIntraRate { get; set; }
    /// <summary>
    /// 临近交割合约组合保证金系数
    /// </summary>
    public double DeliveryIntraRate { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public RULEIntraParameterField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcRULEIntraParameterField结构体</param>
    public RULEIntraParameterField(CThostFtdcRULEIntraParameterField field)
    {
        TradingDay = field.TradingDay;
        ExchangeId = field.ExchangeId;
        ProdFamilyCode = field.ProdFamilyCode;
        StdInstrumentId = field.StdInstrumentId;
        StdInstrMargin = field.StdInstrMargin;
        UsualIntraRate = field.UsualIntraRate;
        DeliveryIntraRate = field.DeliveryIntraRate;
    }
}