using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询二级代理商信息
/// </summary>
public class QrySecAgentTradeInfoField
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
    /// 获取映射字段 
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQrySecAgentTradeInfoField GetMapField()
    {
        return new CThostFtdcQrySecAgentTradeInfoField
        {
            BrokerId = BrokerId,
            BrokerSecAgentId = BrokerSecAgentId
        };
    }
}
