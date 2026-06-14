using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPBM品种内对锁仓折扣参数查询
/// </summary>
public class QrySPBMIntraParameterField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 品种代码
    /// </summary>
    public string ProdFamilyCode { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    public CThostFtdcQrySPBMIntraParameterField GetMapField()
    {
        return new CThostFtdcQrySPBMIntraParameterField
        {
            ExchangeId = ExchangeId,
            ProdFamilyCode = ProdFamilyCode
        };
    }
}
