using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 请求查询转帐流水
/// </summary>
public class QryTransferSerialField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 银行编码
    /// </summary>
    public string BankId { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryTransferSerialField GetMapField()
    {
        return new CThostFtdcQryTransferSerialField
        {
            BrokerId = BrokerId,
            AccountId = AccountId,
            BankId = BankId,
            CurrencyId = CurrencyId
        };
    }
}
