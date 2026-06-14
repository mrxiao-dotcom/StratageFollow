using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者商品组SPMM记录查询
/// </summary>
public class QryInvestorCommoditySPMMMarginField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 商品组代码
    /// </summary>
    public string CommodityId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryInvestorCommoditySPMMMarginField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryInvestorCommoditySPMMMarginField对象</returns>
    public CThostFtdcQryInvestorCommoditySPMMMarginField GetMapField()
    {
        return new CThostFtdcQryInvestorCommoditySPMMMarginField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            CommodityId = CommodityId
        };
    }
}
