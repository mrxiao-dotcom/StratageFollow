using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS跨品种风险折抵参数查询
/// </summary>
public class QryRCAMSInterParameterField
{
    /// <summary>
    /// 商品群代码
    /// </summary>
    public string ProductGroupId { get; set; } = string.Empty;

    /// <summary>
    /// 产品组合代码1
    /// </summary>
    public string CombProduct1 { get; set; } = string.Empty;

    /// <summary>
    /// 产品组合代码2
    /// </summary>
    public string CombProduct2 { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryRCAMSInterParameterField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryRCAMSInterParameterField对象</returns>
    public CThostFtdcQryRCAMSInterParameterField GetMapField()
    {
        return new CThostFtdcQryRCAMSInterParameterField
        {
            ProductGroupId = ProductGroupId,
            CombProduct1 = CombProduct1,
            CombProduct2 = CombProduct2
        };
    }
}