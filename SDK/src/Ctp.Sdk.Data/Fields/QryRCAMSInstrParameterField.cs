using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS同合约风险对冲参数查询
/// </summary>
public class QryRCAMSInstrParameterField
{
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryRCAMSInstrParameterField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryRCAMSInstrParameterField对象</returns>
    public CThostFtdcQryRCAMSInstrParameterField GetMapField()
    {
        return new CThostFtdcQryRCAMSInstrParameterField
        {
            ProductId = ProductId
        };
    }
}