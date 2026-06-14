using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 二级代理操作员银期权限
/// </summary>
public class SecAgentACIdMapField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 资金账户
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 币种
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 境外中介机构资金帐号
    /// </summary>
    public string BrokerSecAgentId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public SecAgentACIdMapField()
    {
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="field"></param>
    public SecAgentACIdMapField(CThostFtdcSecAgentACIdMapField field)
    {
        BrokerId = field.BrokerId;
        UserId = field.UserId;
        AccountId = field.AccountId;
        CurrencyId = field.CurrencyId;
        BrokerSecAgentId = field.BrokerSecAgentId;
    }
}
