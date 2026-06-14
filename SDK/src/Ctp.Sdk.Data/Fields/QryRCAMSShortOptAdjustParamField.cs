using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS空头期权风险调整参数查询
/// </summary>
public class QryRCAMSShortOptAdjustParamField
{
    /// <summary>
    /// 产品组合代码
    /// </summary>
    public string CombProductId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryRCAMSShortOptAdjustParamField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryRCAMSShortOptAdjustParamField对象</returns>
    public CThostFtdcQryRCAMSShortOptAdjustParamField GetMapField()
    {
        return new CThostFtdcQryRCAMSShortOptAdjustParamField
        {
            CombProductId = CombProductId
        };
    }
}