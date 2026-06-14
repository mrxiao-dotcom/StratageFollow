using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 产品报价汇率查询
/// </summary>
public class QryProductExchRateField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段的对象
    /// </summary>
    public CThostFtdcQryProductExchRateField GetMapField()
    {
        return new CThostFtdcQryProductExchRateField
        {
            ExchangeId = ExchangeId,
            ProductId = ProductId
        };
    }
}
