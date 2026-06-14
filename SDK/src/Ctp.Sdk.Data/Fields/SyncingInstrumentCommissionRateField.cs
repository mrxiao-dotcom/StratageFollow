using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 正在同步中的合约手续费率
/// </summary>
public class SyncingInstrumentCommissionRateField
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
}
