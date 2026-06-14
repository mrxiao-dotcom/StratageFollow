using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPBM期货合约保证金参数
/// </summary>
public class SPBMFutureParameterField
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
    /// 品种代码
    /// </summary>
    public string ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 期货合约因子
    /// </summary>
    public int Cvf { get; set; }
    /// <summary>
    /// 阶段标识
    /// </summary>
    public TimeRangeType TimeRange { get; set; }
    /// <summary>
    /// 品种保证金标准
    /// </summary>
    public double MarginRate { get; set; }
    /// <summary>
    /// 期货合约内部对锁仓费率折扣比例
    /// </summary>
    public double LockRateX { get; set; }
    /// <summary>
    /// 提高保证金标准
    /// </summary>
    public double AddOnRate { get; set; }
    /// <summary>
    /// 昨结算价
    /// </summary>
    public double PreSettlementPrice { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMFutureParameterField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMFutureParameterField(CThostFtdcSPBMFutureParameterField spbmFutureParameter)
    {
        TradingDay = spbmFutureParameter.TradingDay;
        ExchangeId = spbmFutureParameter.ExchangeId;
        InstrumentId = spbmFutureParameter.InstrumentId;
        ProdFamilyCode = spbmFutureParameter.ProdFamilyCode;
        Cvf = spbmFutureParameter.Cvf;
        TimeRange = spbmFutureParameter.TimeRange;
        MarginRate = spbmFutureParameter.MarginRate;
        LockRateX = spbmFutureParameter.LockRateX;
        AddOnRate = spbmFutureParameter.AddOnRate;
        PreSettlementPrice = spbmFutureParameter.PreSettlementPrice;
    }
}
