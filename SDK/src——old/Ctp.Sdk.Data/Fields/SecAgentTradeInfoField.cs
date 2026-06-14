namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 二级代理商信息
/// </summary>
public class SecAgentTradeInfoField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 境外中介机构资金帐号
    /// </summary>
    public string BrokerSecAgentId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 二级代理商姓名
    /// </summary>
    public string LongCustomerName { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public SecAgentTradeInfoField()
    {
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="field"></param>
    public SecAgentTradeInfoField(Structs.CThostFtdcSecAgentTradeInfoField field)
    {
        BrokerId = field.BrokerId;
        BrokerSecAgentId = field.BrokerSecAgentId;
        InvestorId = field.InvestorId;
        LongCustomerName = field.LongCustomerName;
    }
}
