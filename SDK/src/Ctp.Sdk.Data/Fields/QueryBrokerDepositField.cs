namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询经纪公司资金
/// </summary>
public class QueryBrokerDepositField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
}
