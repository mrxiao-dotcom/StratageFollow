using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RULE合约保证金参数查询
/// </summary>
public class QryRULEInstrParameterField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;

    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryRULEInstrParameterField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryRULEInstrParameterField对象</returns>
    public CThostFtdcQryRULEInstrParameterField GetMapField()
    {
        return new CThostFtdcQryRULEInstrParameterField
        {
            ExchangeId = ExchangeId,
            InstrumentId = InstrumentId
        };
    }
}