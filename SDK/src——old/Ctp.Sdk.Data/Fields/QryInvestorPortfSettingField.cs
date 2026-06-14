using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者新组保设置查询
/// </summary>
public class QryInvestorPortfSettingField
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
    /// 投资者编号
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;

    /// <summary>
    /// 将当前对象转换为CThostFtdcQryInvestorPortfSettingField对象
    /// </summary>
    /// <returns>转换后的CThostFtdcQryInvestorPortfSettingField对象</returns>
    public CThostFtdcQryInvestorPortfSettingField GetMapField()
    {
        return new CThostFtdcQryInvestorPortfSettingField
        {
            ExchangeId = ExchangeId,
            BrokerId = BrokerId,
            InvestorId = InvestorId
        };
    }
}