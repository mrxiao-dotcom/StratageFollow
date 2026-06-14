using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者结算结果
/// </summary>
public class SettlementInfoField
{
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 序号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 消息正文
    /// </summary>
    public byte[] Content { get; set; } = [];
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
    public SettlementInfoField() { }
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="field"></param>
    public SettlementInfoField(CThostFtdcSettlementInfoField field)
    {
        TradingDay = field.TradingDay;
        SettlementId = field.SettlementId;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        SequenceNo = field.SequenceNo;
        Content = field.Content;
        AccountId = field.AccountId;
        CurrencyId = field.CurrencyId;
    }
}
