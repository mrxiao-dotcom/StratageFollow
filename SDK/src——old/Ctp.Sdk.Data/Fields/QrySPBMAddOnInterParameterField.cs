using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// SPBM附加跨品种抵扣参数查询
/// </summary>
public class QrySPBMAddOnInterParameterField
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
    /// 将当前对象转换为CThostFtdcQrySPBMAddOnInterParameterField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQrySPBMAddOnInterParameterField对象</returns>
    public CThostFtdcQrySPBMAddOnInterParameterField GetMapField()
    {
        return new CThostFtdcQrySPBMAddOnInterParameterField
        {
            ExchangeId = ExchangeId,
            Leg1ProdFamilyCode = Leg1ProdFamilyCode,
            Leg2ProdFamilyCode = Leg2ProdFamilyCode
        };
    }
}