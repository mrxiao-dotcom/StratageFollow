using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询转帐银行
/// </summary>
public class QryTransferBankField
{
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
    public CThostFtdcQryTransferBankField GetMapField()
    {
        return new CThostFtdcQryTransferBankField
        {
            BankId = BankId,
            BankBrchId = BankBrchId
        };
    }
}
