using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易所状态
/// </summary>
public class ExchangeSequenceField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 序号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 合约交易状态
    /// </summary>
    public InstrumentStatusType MarketStatus { get; set; }
}
