namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询合约状态
/// </summary>
public class QryInstrumentStatusField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
}
