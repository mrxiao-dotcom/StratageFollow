using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询二级代理商资金校验模式
/// </summary>
public class QrySecAgentCheckModeField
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
    /// 获取映射字段
    /// </summary>
    /// <returns>映射字段</returns>
    public CThostFtdcQrySecAgentCheckModeField GetMapField()
    {
        return new CThostFtdcQrySecAgentCheckModeField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId
        };
    }
}
