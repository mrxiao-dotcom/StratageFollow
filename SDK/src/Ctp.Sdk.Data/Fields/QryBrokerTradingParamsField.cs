using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询经纪公司交易参数
/// </summary>
public class QryBrokerTradingParamsField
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
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;

    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;

    /// <summary>
    /// 将字段映射为结构体
    /// </summary>
    /// <returns>结构体</returns>
    public CThostFtdcQryBrokerTradingParamsField GetMapField()
    {
        return new CThostFtdcQryBrokerTradingParamsField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            CurrencyId = CurrencyId,
            AccountId = AccountId
        };
    }
}
