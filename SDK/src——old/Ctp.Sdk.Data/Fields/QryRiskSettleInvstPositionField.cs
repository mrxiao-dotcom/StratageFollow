using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者风险结算持仓查询
/// </summary>
public class QryRiskSettleInvstPositionField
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
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryRiskSettleInvstPositionField GetMapField()
    {
        return new CThostFtdcQryRiskSettleInvstPositionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InstrumentId = InstrumentId
        };
    }
}
