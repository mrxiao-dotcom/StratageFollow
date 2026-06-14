using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 转帐银行
/// </summary>
public class TransferBankField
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
    /// 银行名称
    /// </summary>
    public string BankName { get; set; } = string.Empty;
    /// <summary>
    /// 是否活跃
    /// </summary>
    public int IsActive { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public TransferBankField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="transferBank"></param>
    public TransferBankField(CThostFtdcTransferBankField transferBank)
    {
        BankId = transferBank.BankId;
        BankBrchId = transferBank.BankBrchId;
        BankName = transferBank.BankName;
        IsActive = transferBank.IsActive;
    }
}
