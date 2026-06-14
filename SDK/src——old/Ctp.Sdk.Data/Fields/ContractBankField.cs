using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询签约银行响应
/// </summary>
public class ContractBankField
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
    /// 银行名称
    /// </summary>
    public string BankName { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public ContractBankField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="field"></param>
    public ContractBankField(CThostFtdcContractBankField field)
    {
        BrokerId = field.BrokerId;
        BankId = field.BankId;
        BankBrchId = field.BankBrchId;
        BankName = field.BankName;
    }

}
