using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询产品组
/// </summary>
public class QryProductGroupField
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
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryProductGroupField GetMapField()
    {
        return new CThostFtdcQryProductGroupField
        {
            ExchangeId = ExchangeId,
            ProductId = ProductId,
            Reserve1 = ProductId
        };
    }
}
