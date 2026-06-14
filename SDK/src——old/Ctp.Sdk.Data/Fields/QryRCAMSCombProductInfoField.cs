using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS产品组合信息查询
/// </summary>
public class QryRCAMSCombProductInfoField
{
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;

    /// <summary>
    /// 商品组代码
    /// </summary>
    public string CombProductId { get; set; } = string.Empty;

    /// <summary>
    /// 商品群代码
    /// </summary>
    public string ProductGroupId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryRCAMSCombProductInfoField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryRCAMSCombProductInfoField对象</returns>
    public CThostFtdcQryRCAMSCombProductInfoField GetMapField()
    {
        return new CThostFtdcQryRCAMSCombProductInfoField
        {
            ProductId = ProductId,
            CombProductId = CombProductId,
            ProductGroupId = ProductGroupId
        };
    }
}