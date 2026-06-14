using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询交易事件通知
/// </summary>
public class QryTradingNoticeField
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
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryTradingNoticeField GetMapField()
    {
        return new CThostFtdcQryTradingNoticeField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            InvestUnitId = InvestUnitId
        };
    }
}
