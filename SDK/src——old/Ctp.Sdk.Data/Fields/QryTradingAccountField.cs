using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询资金账户
/// </summary>
public class QryTradingAccountField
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
    /// 业务类型
    /// 1:期货
    /// 2:证券
    /// </summary>
    public BizTypeType BizType { get; set; }
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryTradingAccountField GetMapField()
    {
        return new CThostFtdcQryTradingAccountField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            CurrencyId = CurrencyId,
            BizType = BizType,
            AccountId = AccountId
        };
    }
}
