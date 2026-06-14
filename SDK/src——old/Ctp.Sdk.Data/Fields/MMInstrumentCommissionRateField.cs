using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 做市商合约手续费率
/// </summary>
public class MMInstrumentCommissionRateField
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
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public MMInstrumentCommissionRateField()
    {
    }

    /// <summary>
    /// 从CTP结构体创建实例
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field">CTP结构体</param>
    public MMInstrumentCommissionRateField(TradeVersion tradeVersion, CThostFtdcMMInstrumentCommissionRateField field)
    {
        InvestorRange = field.InvestorRange;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        OpenRatioByMoney = field.OpenRatioByMoney;
        OpenRatioByVolume = field.OpenRatioByVolume;
        CloseRatioByMoney = field.CloseRatioByMoney;
        CloseRatioByVolume = field.CloseRatioByVolume;
        CloseTodayRatioByMoney = field.CloseTodayRatioByMoney;
        CloseTodayRatioByVolume = field.CloseTodayRatioByVolume;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
    }
}
