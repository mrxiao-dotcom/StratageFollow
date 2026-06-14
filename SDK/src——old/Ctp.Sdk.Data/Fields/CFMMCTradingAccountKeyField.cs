using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 保证金监管系统经纪公司资金账户密钥
/// </summary>
public class CFMMCTradingAccountKeyField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司统一编码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 密钥编号
    /// </summary>
    public int KeyId { get; set; }
    /// <summary>
    /// 动态密钥
    /// </summary>
    public string CurrentKey { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public CFMMCTradingAccountKeyField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="field"></param>
    public CFMMCTradingAccountKeyField(CThostFtdcCFMMCTradingAccountKeyField field)
    {
        BrokerId = field.BrokerId;
        ParticipantId = field.ParticipantId;
        AccountId = field.AccountId;
        KeyId = field.KeyId;
        CurrentKey = field.CurrentKey;
    }
}
