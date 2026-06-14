using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPMM合约参数查询
/// </summary>
public class QrySPMMInstParamField
{
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQrySPMMInstParamField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQrySPMMInstParamField对象</returns>
    public CThostFtdcQrySPMMInstParamField GetMapField()
    {
        return new CThostFtdcQrySPMMInstParamField
        {
            InstrumentId = InstrumentId
        };
    }
}
