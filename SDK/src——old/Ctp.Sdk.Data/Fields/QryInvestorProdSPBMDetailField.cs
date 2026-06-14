using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者产品SPBM明细查询
/// </summary>
public class QryInvestorProdSPBMDetailField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 品种代码
    /// </summary>
    public string ProdFamilyCode { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryInvestorProdSPBMDetailField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryInvestorProdSPBMDetailField对象</returns>
    public CThostFtdcQryInvestorProdSPBMDetailField GetMapField()
    {
        return new CThostFtdcQryInvestorProdSPBMDetailField
        {
            ExchangeId = ExchangeId,
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ProdFamilyCode = ProdFamilyCode
        };
    }
}
