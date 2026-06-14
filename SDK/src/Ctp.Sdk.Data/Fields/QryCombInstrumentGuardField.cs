using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 组合合约安全系数查询
/// </summary>
public class QryCombInstrumentGuardField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    public CThostFtdcQryCombInstrumentGuardField GetMapField()
    {
        return new CThostFtdcQryCombInstrumentGuardField
        {
            BrokerId = BrokerId,
            ExchangeId = ExchangeId,
            InstrumentId = InstrumentId
        };
    }
}
