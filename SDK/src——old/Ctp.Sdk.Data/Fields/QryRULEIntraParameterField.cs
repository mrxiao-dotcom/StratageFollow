using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RULE品种内对锁仓折扣参数查询
/// </summary>
public class QryRULEIntraParameterField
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
    /// 将当前对象转换为CThostFtdcQryRULEIntraParameterField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryRULEIntraParameterField对象</returns>
    public CThostFtdcQryRULEIntraParameterField GetMapField()
    {
        return new CThostFtdcQryRULEIntraParameterField
        {
            ExchangeId = ExchangeId,
            ProdFamilyCode = ProdFamilyCode
        };
    }
}