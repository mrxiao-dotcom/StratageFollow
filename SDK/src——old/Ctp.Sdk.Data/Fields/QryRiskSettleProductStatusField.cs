using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 风险结算产品查询
/// </summary>
public class QryRiskSettleProductStatusField
{
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryRiskSettleProductStatusField GetMapField()
    {
        return new CThostFtdcQryRiskSettleProductStatusField { ProductId = ProductId };
    }
}
