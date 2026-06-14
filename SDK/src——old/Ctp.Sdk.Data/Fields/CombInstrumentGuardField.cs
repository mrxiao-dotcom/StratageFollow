using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 组合合约安全系数
/// </summary>
public class CombInstrumentGuardField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 
    /// </summary>
    public double GuarantRatio { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public CombInstrumentGuardField()
    {
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="field"></param>
    public CombInstrumentGuardField(TradeVersion tradeVersion, CThostFtdcCombInstrumentGuardField field)
    {
        BrokerId = field.BrokerId;
        GuarantRatio = field.GuarantRatio;
        ExchangeId = field.ExchangeId;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
    }
}
