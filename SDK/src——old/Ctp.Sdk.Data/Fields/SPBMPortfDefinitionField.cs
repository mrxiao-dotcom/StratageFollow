using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 组合保证金套餐
/// </summary>
public class SPBMPortfDefinitionField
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
    /// 是否启用SPBM
    /// </summary>
    public int IsSPBM { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMPortfDefinitionField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMPortfDefinitionField(CThostFtdcSPBMPortfDefinitionField spbmPortfDefinition)
    {
        ExchangeId = spbmPortfDefinition.ExchangeId;
        PortfolioDefId = spbmPortfDefinition.PortfolioDefId;
        ProdFamilyCode = spbmPortfDefinition.ProdFamilyCode;
        IsSPBM = spbmPortfDefinition.IsSPBM;
    }
}
