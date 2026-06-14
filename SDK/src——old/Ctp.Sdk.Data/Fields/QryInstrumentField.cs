using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询合约
/// </summary>
public class QryInstrumentField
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
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryInstrumentField GetMapField()
    {
        return new CThostFtdcQryInstrumentField
        {
            ExchangeId = ExchangeId,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId,
            ExchangeInstId = ExchangeInstId,
            Reserve2 = ExchangeInstId,
            ProductId = ProductId,
            Reserve3 = ProductId,
        };
    }
}
