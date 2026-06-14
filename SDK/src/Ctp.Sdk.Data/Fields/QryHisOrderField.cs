namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询报单
/// </summary>
public class QryHisOrderField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 报单编号
    /// </summary>
    public string OrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 开始时间
    /// </summary>
    public string InsertTimeStart { get; set; } = string.Empty;
    /// <summary>
    /// 结束时间
    /// </summary>
    public string InsertTimeEnd { get; set; } = string.Empty;
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
}
