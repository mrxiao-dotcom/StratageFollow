using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 经纪公司可提资金算法表
/// </summary>
public class BrokerWithdrawAlgorithmField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 可提资金算法
    /// </summary>
    public AlgorithmType WithdrawAlgorithm { get; set; }
    /// <summary>
    /// 资金使用率
    /// </summary>
    public double UsingRatio { get; set; }
    /// <summary>
    /// 可提是否包含平仓盈利
    /// </summary>
    public IncludeCloseProfitType IncludeCloseProfit { get; set; }
    /// <summary>
    /// 本日无仓且无成交客户是否受可提比例限制
    /// </summary>
    public AllWithoutTradeType AllWithoutTrade { get; set; }
    /// <summary>
    /// 可用是否包含平仓盈利
    /// </summary>
    public IncludeCloseProfitType AvailIncludeCloseProfit { get; set; }
    /// <summary>
    /// 是否启用用户事件
    /// </summary>
    public int IsBrokerUserEvent { get; set; }
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 货币质押比率
    /// </summary>
    public double FundMortgageRatio { get; set; }
    /// <summary>
    /// 权益算法
    /// </summary>
    public BalanceAlgorithmType BalanceAlgorithm { get; set; }
}
