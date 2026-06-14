using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询客户通知
/// </summary>
public class QryNoticeField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryNoticeField GetMapField()
    {
        return new CThostFtdcQryNoticeField { BrokerId = BrokerId };
    }
}
