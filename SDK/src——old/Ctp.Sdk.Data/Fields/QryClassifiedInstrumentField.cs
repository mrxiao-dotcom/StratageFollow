using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询分类合约
/// </summary>
public class QryClassifiedInstrumentField
{
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;
    /// <summary>
    /// 合约交易状态
    /// </summary>
    public TradingTypeType TradingType { get; set; }
    /// <summary>
    /// 合约分类类型
    /// </summary>
    public ClassTypeType ClassType { get; set; }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryClassifiedInstrumentField GetMapField()
    {
        return new CThostFtdcQryClassifiedInstrumentField
        {
            InstrumentId = InstrumentId,
            ExchangeId = ExchangeId,
            ExchangeInstId = ExchangeInstId,
            ProductId = ProductId,
            TradingType = TradingType,
            ClassType = ClassType
        };
    }
}
