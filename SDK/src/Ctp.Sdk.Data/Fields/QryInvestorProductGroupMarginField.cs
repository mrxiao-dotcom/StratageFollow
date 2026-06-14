using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询投资者品种/跨品种保证金
/// </summary>
public class QryInvestorProductGroupMarginField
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
    /// 品种/跨品种标示
    /// </summary>
    public string ProductGroupId { get; set; } = string.Empty;
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryInvestorProductGroupMarginField GetMapField()
    {
        return new CThostFtdcQryInvestorProductGroupMarginField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ProductGroupId = ProductGroupId,
            HedgeFlag = HedgeFlag,
            ExchangeId = ExchangeId,
            InvestUnitId = InvestUnitId
        };
    }
}
