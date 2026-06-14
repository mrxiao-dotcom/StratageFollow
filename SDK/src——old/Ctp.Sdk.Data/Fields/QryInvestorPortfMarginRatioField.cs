using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者新型组合保证金系数查询
/// </summary>
public class QryInvestorPortfMarginRatioField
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
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryInvestorPortfMarginRatioField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryInvestorPortfMarginRatioField对象</returns>
    public CThostFtdcQryInvestorPortfMarginRatioField GetMapField()
    {
        return new CThostFtdcQryInvestorPortfMarginRatioField
        {
            InvestorId = InvestorId,
            BrokerId = BrokerId,
            ExchangeId = ExchangeId
        };
    }
}
