using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者结算结果确认信息
/// </summary>
public class SettlementInfoConfirmField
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
    /// 确认日期
    /// </summary>
    public string ConfirmDate { get; set; } = string.Empty;
    /// <summary>
    /// 确认时间
    /// </summary>
    public string ConfirmTime { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public SettlementInfoConfirmField() { }
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="field"></param>
    public SettlementInfoConfirmField(CThostFtdcSettlementInfoConfirmField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        ConfirmDate = field.ConfirmDate;
        ConfirmTime = field.ConfirmTime;
        SettlementId = field.SettlementId;
        AccountId = field.AccountId;
        CurrencyId = field.CurrencyId;
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcSettlementInfoConfirmField GetMapField()
    {
        return new CThostFtdcSettlementInfoConfirmField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            ConfirmDate = ConfirmDate,
            ConfirmTime = ConfirmTime,
            SettlementId = SettlementId,
            AccountId = AccountId,
            CurrencyId = CurrencyId
        };
    }
}
