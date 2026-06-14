using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPBM跨品种抵扣参数
/// </summary>
public class SPBMInterParameterField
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
    /// 品种间对锁仓费率折扣比例
    /// </summary>
    public double InterRateZ { get; set; }
    /// <summary>
    /// 第一腿构成品种
    /// </summary>
    public string Leg1ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 第二腿构成品种
    /// </summary>
    public string Leg2ProdFamilyCode { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMInterParameterField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMInterParameterField(CThostFtdcSPBMInterParameterField spbmInterParameter)
    {
        TradingDay = spbmInterParameter.TradingDay;
        ExchangeId = spbmInterParameter.ExchangeId;
        SpreadId = spbmInterParameter.SpreadId;
        InterRateZ = spbmInterParameter.InterRateZ;
        Leg1ProdFamilyCode = spbmInterParameter.Leg1ProdFamilyCode;
        Leg2ProdFamilyCode = spbmInterParameter.Leg2ProdFamilyCode;
    }
}
