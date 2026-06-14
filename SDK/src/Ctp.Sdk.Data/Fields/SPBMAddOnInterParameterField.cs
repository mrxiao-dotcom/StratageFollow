using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPBM附加跨品种抵扣参数
/// </summary>
public class SPBMAddOnInterParameterField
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
    /// 优先级
    /// </summary>
    public int SpreadId { get; set; }
    /// <summary>
    /// 品种间对锁仓附加费率折扣比例
    /// </summary>
    public double AddOnInterRateZ2 { get; set; }
    /// <summary>
    /// 第一腿构成品种
    /// </summary>
    public string Leg1ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 第二腿构成品种
    /// </summary>
    public string Leg2ProdFamilyCode { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public SPBMAddOnInterParameterField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcSPBMAddOnInterParameterField结构体</param>
    public SPBMAddOnInterParameterField(CThostFtdcSPBMAddOnInterParameterField field)
    {
        TradingDay = field.TradingDay;
        ExchangeId = field.ExchangeId;
        SpreadId = field.SpreadId;
        AddOnInterRateZ2 = field.AddOnInterRateZ2;
        Leg1ProdFamilyCode = field.Leg1ProdFamilyCode;
        Leg2ProdFamilyCode = field.Leg2ProdFamilyCode;
    }
}