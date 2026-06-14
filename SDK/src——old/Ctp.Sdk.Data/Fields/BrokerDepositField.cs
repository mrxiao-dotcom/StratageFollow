namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 经纪公司资金
/// </summary>
public class BrokerDepositField
{
    /// <summary>
    /// 交易日期
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 会员代码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 上次结算准备金
    /// </summary>
    public double PreBalance { get; set; }
    /// <summary>
    /// 当前保证金总额
    /// </summary>
    public double CurrMargin { get; set; }
    /// <summary>
    /// 平仓盈亏
    /// </summary>
    public double CloseProfit { get; set; }
    /// <summary>
    /// 期货结算准备金
    /// </summary>
    public double Balance { get; set; }
    /// <summary>
    /// 入金金额
    /// </summary>
    public double Deposit { get; set; }
    /// <summary>
    /// 出金金额
    /// </summary>
    public double Withdraw { get; set; }
    /// <summary>
    /// 可提资金
    /// </summary>
    public double Available { get; set; }
    /// <summary>
    /// 冻结的保证金
    /// </summary>
    public double FrozenMargin { get; set; }
}
