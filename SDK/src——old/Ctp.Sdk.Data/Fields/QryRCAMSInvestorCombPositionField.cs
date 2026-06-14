using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// RCAMS策略组合持仓查询
/// </summary>
public class QryRCAMSInvestorCombPositionField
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
    /// 组合合约代码
    /// </summary>
    public string CombInstrumentId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryRCAMSInvestorCombPositionField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryRCAMSInvestorCombPositionField对象</returns>
    public CThostFtdcQryRCAMSInvestorCombPositionField GetMapField()
    {
        return new CThostFtdcQryRCAMSInvestorCombPositionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InstrumentId = InstrumentId,
            CombInstrumentId = CombInstrumentId
        };
    }
}