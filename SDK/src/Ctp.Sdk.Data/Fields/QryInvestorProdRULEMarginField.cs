using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者产品RULE保证金查询
/// </summary>
public class QryInvestorProdRULEMarginField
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
    /// 商品群号
    /// </summary>
    public int CommodityGroupId { get; set; }

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryInvestorProdRULEMarginField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryInvestorProdRULEMarginField对象</returns>
    public CThostFtdcQryInvestorProdRULEMarginField GetMapField()
    {
        return new CThostFtdcQryInvestorProdRULEMarginField
        {
            ExchangeId = ExchangeId,
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ProdFamilyCode = ProdFamilyCode,
            CommodityGroupId = CommodityGroupId
        };
    }
}