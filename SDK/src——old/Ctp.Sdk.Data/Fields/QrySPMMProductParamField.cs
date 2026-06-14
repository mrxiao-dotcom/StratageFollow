using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPMM产品参数查询
/// </summary>
public class QrySPMMProductParamField
{
    /// <summary>
    /// 产品代码
    /// </summary>
    public string ProductId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQrySPMMProductParamField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQrySPMMProductParamField对象</returns>
    public CThostFtdcQrySPMMProductParamField GetMapField()
    {
        return new CThostFtdcQrySPMMProductParamField
        {
            ProductId = ProductId
        };
    }
}
