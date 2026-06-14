using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPBM品种内对锁仓折扣参数
/// </summary>
public class SPBMIntraParameterField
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
    /// 品种内合约间对锁仓费率折扣比例
    /// </summary>
    public double IntraRateY { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMIntraParameterField() { }
    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMIntraParameterField(CThostFtdcSPBMIntraParameterField spbmIntraParameter)
    {
        TradingDay = spbmIntraParameter.TradingDay;
        ExchangeId = spbmIntraParameter.ExchangeId;
        ProdFamilyCode = spbmIntraParameter.ProdFamilyCode;
        IntraRateY = spbmIntraParameter.IntraRateY;
    }
}
