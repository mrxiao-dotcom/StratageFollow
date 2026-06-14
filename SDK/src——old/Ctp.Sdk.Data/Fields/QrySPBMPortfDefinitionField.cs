using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 组合保证金套餐查询
/// </summary>
public class QrySPBMPortfDefinitionField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 组合保证金套餐代码
    /// </summary>
    public int PortfolioDefId { get; set; }
    /// <summary>
    /// 品种代码
    /// </summary>
    public string ProdFamilyCode { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQrySPBMPortfDefinitionField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQrySPBMPortfDefinitionField对象</returns>
    public CThostFtdcQrySPBMPortfDefinitionField GetMapField()
    {
        return new CThostFtdcQrySPBMPortfDefinitionField
        {
            ExchangeId = ExchangeId,
            PortfolioDefId = PortfolioDefId,
            ProdFamilyCode = ProdFamilyCode
        };
    }
}
