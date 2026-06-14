using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPBM跨品种抵扣参数查询
/// </summary>
public class QrySPBMInterParameterField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 第一腿构成品种
    /// </summary>
    public string Leg1ProdFamilyCode { get; set; } = string.Empty;
    /// <summary>
    /// 第二腿构成品种
    /// </summary>
    public string Leg2ProdFamilyCode { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQrySPBMInterParameterField GetMapField()
    {

        return new CThostFtdcQrySPBMInterParameterField
        {
            ExchangeId = ExchangeId,
            Leg1ProdFamilyCode = Leg1ProdFamilyCode,
            Leg2ProdFamilyCode = Leg2ProdFamilyCode,
        };
    }
}
