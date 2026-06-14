using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询产品
/// </summary>
public class QryProductField
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public ProductClassType ProductClass { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryProductField GetMapField()
    {
        return new CThostFtdcQryProductField
        {
            ProductClass = ProductClass,
            ExchangeId = ExchangeId,
            ProductId = ProductId,
            Reserve1 = ProductId
        };
    }
}
