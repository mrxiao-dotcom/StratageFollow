using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS品种内风险对冲参数查询
/// </summary>
public class QryRCAMSIntraParameterField
{
    /// <summary>
    /// 产品组合代码
    /// </summary>
    public string CombProductId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryRCAMSIntraParameterField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryRCAMSIntraParameterField对象</returns>
    public CThostFtdcQryRCAMSIntraParameterField GetMapField()
    {
        return new CThostFtdcQryRCAMSIntraParameterField
        {
            CombProductId = CombProductId
        };
    }
}