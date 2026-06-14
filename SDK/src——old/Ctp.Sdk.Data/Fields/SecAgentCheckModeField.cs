using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 二级代理商资金校验模式
/// </summary>
public class SecAgentCheckModeField
{
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 币种
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 境外中介机构资金帐号
    /// </summary>
    public string BrokerSecAgentId { get; set; } = string.Empty;
    /// <summary>
    /// 是否需要校验自己的资金账户
    /// </summary>
    public int CheckSelfAccount { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public SecAgentCheckModeField()
    {
    }

    /// <summary>
    /// 从CThostFtdcSecAgentCheckModeField创建SecAgentCheckModeField实例
    /// </summary>
    /// <param name="field">CThostFtdcSecAgentCheckModeField实例</param>
    public SecAgentCheckModeField(CThostFtdcSecAgentCheckModeField field)
    {
        InvestorId = field.InvestorId;
        BrokerId = field.BrokerId;
        CurrencyId = field.CurrencyId;
        BrokerSecAgentId = field.BrokerSecAgentId;
        CheckSelfAccount = field.CheckSelfAccount;
    }
}
