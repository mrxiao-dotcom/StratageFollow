using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 二级代理操作员银期权限查询
/// </summary>
public class QrySecAgentACIdMapField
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
    /// 获取映射对象
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQrySecAgentACIdMapField GetMapField()
    {
        return new CThostFtdcQrySecAgentACIdMapField
        {
            BrokerId = BrokerId,
            UserId = UserId,
            AccountId = AccountId,
            CurrencyId = CurrencyId
        };
    }
}
