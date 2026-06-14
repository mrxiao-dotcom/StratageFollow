using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询交易所
/// </summary>
public class QryExchangeField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryExchangeField GetMapField()
    {
        return new CThostFtdcQryExchangeField
        {
            ExchangeId = ExchangeId
        };
    }
}
