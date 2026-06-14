using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;
/// <summary>
/// 投资者商品群SPMM记录查询
/// </summary>
public class QryInvestorCommodityGroupSPMMMarginField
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
    /// 商品群代码
    /// </summary>
    public string CommodityGroupId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryInvestorCommodityGroupSPMMMarginField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryInvestorCommodityGroupSPMMMarginField对象</returns>
    public CThostFtdcQryInvestorCommodityGroupSPMMMarginField GetMapField()
    {
        return new CThostFtdcQryInvestorCommodityGroupSPMMMarginField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            CommodityGroupId = CommodityGroupId
        };
    }
}
