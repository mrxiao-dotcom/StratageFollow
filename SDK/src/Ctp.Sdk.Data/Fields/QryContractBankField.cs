using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询签约银行请求
/// </summary>
public class QryContractBankField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 银行代码
    /// </summary>
    public string BankId { get; set; } = string.Empty;
    /// <summary>
    /// 银行分中心代码
    /// </summary>
    public string BankBrchId { get; set; } = string.Empty;

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcQryContractBankField GetMapField()
    {
        return new CThostFtdcQryContractBankField
        {
            BrokerId = BrokerId,
            BankId = BankId,
            BankBrchId = BankBrchId
        };
    }
}
