using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 合约手续费率
/// </summary>
public class InstrumentCommissionRateField
{
    /// <summary>
    /// 投资者范围
    /// </summary>
    public InvestorRangeType InvestorRange { get; set; }
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 开仓手续费率
    /// </summary>
    public double OpenRatioByMoney { get; set; }
    /// <summary>
    /// 开仓手续费
    /// </summary>
    public double OpenRatioByVolume { get; set; }
    /// <summary>
    /// 平仓手续费率
    /// </summary>
    public double CloseRatioByMoney { get; set; }
    /// <summary>
    /// 平仓手续费
    /// </summary>
    public double CloseRatioByVolume { get; set; }
    /// <summary>
    /// 平今手续费率
    /// </summary>
    public double CloseTodayRatioByMoney { get; set; }
    /// <summary>
    /// 平今手续费
    /// </summary>
    public double CloseTodayRatioByVolume { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 业务类型
    /// </summary>
    public BizTypeType BizType { get; set; }
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 构造函数
    /// </summary>
    public InstrumentCommissionRateField() { }
    /// <summary>
    /// 构造函数, 转换补全数据
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="instrumentCommissionRate"></param>
    public InstrumentCommissionRateField(TradeVersion tradeVersion, CThostFtdcInstrumentCommissionRateField instrumentCommissionRate)
    {
        InvestorRange = instrumentCommissionRate.InvestorRange;
        BrokerId = instrumentCommissionRate.BrokerId;
        InvestorId = instrumentCommissionRate.InvestorId;
        OpenRatioByMoney = instrumentCommissionRate.OpenRatioByMoney;
        OpenRatioByVolume = instrumentCommissionRate.OpenRatioByVolume;
        CloseRatioByMoney = instrumentCommissionRate.CloseRatioByMoney;
        CloseRatioByVolume = instrumentCommissionRate.CloseRatioByVolume;
        CloseTodayRatioByMoney = instrumentCommissionRate.CloseTodayRatioByMoney;
        CloseTodayRatioByVolume = instrumentCommissionRate.CloseTodayRatioByVolume;
        ExchangeId = instrumentCommissionRate.ExchangeId;
        BizType = instrumentCommissionRate.BizType;
        InvestUnitId = instrumentCommissionRate.InvestUnitId;
        InstrumentId = tradeVersion.PropertySelected(instrumentCommissionRate.Reserve1, instrumentCommissionRate.InstrumentId);
    }
}
