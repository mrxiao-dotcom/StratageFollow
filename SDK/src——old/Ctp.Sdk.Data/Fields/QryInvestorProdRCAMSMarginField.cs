using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者品种RCAMS保证金查询
/// </summary>
public class QryInvestorProdRCAMSMarginField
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
    /// 产品组合代码
    /// </summary>
    public string CombProductId { get; set; } = string.Empty;

    /// <summary>
    /// 商品群代码
    /// </summary>
    public string ProductGroupId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryInvestorProdRCAMSMarginField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryInvestorProdRCAMSMarginField对象</returns>
    public CThostFtdcQryInvestorProdRCAMSMarginField GetMapField()
    {
        return new CThostFtdcQryInvestorProdRCAMSMarginField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            CombProductId = CombProductId,
            ProductGroupId = ProductGroupId
        };
    }
}