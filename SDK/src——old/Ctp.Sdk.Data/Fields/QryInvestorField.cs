using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询投资者
/// </summary>
public class QryInvestorField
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
    /// <returns></returns>
    public CThostFtdcQryInvestorField GetMapField()
    {
        return new CThostFtdcQryInvestorField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId
        };
    }
}
