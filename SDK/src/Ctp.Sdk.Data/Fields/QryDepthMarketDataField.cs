using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询行情
/// </summary>
public class QryDepthMarketDataField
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
    /// 产品类型
    /// </summary>
	public ProductClassType ProductClass { get; set; }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryDepthMarketDataField GetMapField()
    {
        return new CThostFtdcQryDepthMarketDataField
        {
            ExchangeId = ExchangeId,
            InstrumentId = InstrumentId,
            Reserve1 = InstrumentId,
            ProductClass = ProductClass
        };
    }
}
