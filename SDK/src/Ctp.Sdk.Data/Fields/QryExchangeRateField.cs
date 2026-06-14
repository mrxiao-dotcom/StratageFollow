using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询汇率
/// </summary>
public class QryExchangeRateField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 源币种
    /// </summary>
    public string FromCurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 目标币种
    /// </summary>
    public string ToCurrencyId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryExchangeRateField GetMapField()
    {
        return new CThostFtdcQryExchangeRateField
        {
            BrokerId = BrokerId,
            FromCurrencyId = FromCurrencyId,
            ToCurrencyId = ToCurrencyId
        };
    }
}
