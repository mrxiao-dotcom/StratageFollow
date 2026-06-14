using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 询价
/// </summary>
public class ForQuoteField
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
    /// 询价引用
    /// </summary>
    public string ForQuoteRef { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 本地询价编号
    /// </summary>
    public string ForQuoteLocalId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 会员代码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 客户代码
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所交易员代码
    /// </summary>
    public string TraderId { get; set; } = string.Empty;
    /// <summary>
    /// 安装编号
    /// </summary>
    public int InstallId { get; set; }
    /// <summary>
    /// 报单日期
    /// </summary>
    public string InsertDate { get; set; } = string.Empty;
    /// <summary>
    /// 插入时间
    /// </summary>
    public string InsertTime { get; set; } = string.Empty;
    /// <summary>
    /// 询价状态
    /// </summary>
    public ForQuoteStatusType ForQuoteStatus { get; set; }
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 状态信息
    /// </summary>
    public string StatusMsg { get; set; } = string.Empty;
    /// <summary>
    /// 操作用户代码
    /// </summary>
    public string ActiveUserId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司询价编号
    /// </summary>
    public int BrokerForQutoSeq { get; set; }
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public ForQuoteField()
    {
    }
    /// <summary>
    /// 构造函数    
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="forQuote"></param>
    public ForQuoteField(TradeVersion tradeVersion, CThostFtdcForQuoteField forQuote)
    {
        BrokerId = forQuote.BrokerId;
        InvestorId = forQuote.InvestorId;
        ForQuoteRef = forQuote.ForQuoteRef;
        UserId = forQuote.UserId;
        ForQuoteLocalId = forQuote.ForQuoteLocalId;
        ExchangeId = forQuote.ExchangeId;
        ParticipantId = forQuote.ParticipantId;
        ClientId = forQuote.ClientId;
        TraderId = forQuote.TraderId;
        InstallId = forQuote.InstallId;
        InsertDate = forQuote.InsertDate;
        InsertTime = forQuote.InsertTime;
        ForQuoteStatus = forQuote.ForQuoteStatus;
        FrontId = forQuote.FrontId;
        SessionId = forQuote.SessionId;
        StatusMsg = forQuote.StatusMsg.BytesToString();
        ActiveUserId = forQuote.ActiveUserId;
        BrokerForQutoSeq = forQuote.BrokerForQutoSeq;
        InvestUnitId = forQuote.InvestUnitId;
        MacAddress = forQuote.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(forQuote.Reserve1, forQuote.InstrumentId);
        ExchangeInstId = tradeVersion.PropertySelected(forQuote.Reserve2, forQuote.ExchangeInstId);
        IPAddress = tradeVersion.PropertySelected(forQuote.Reserve3, forQuote.IPAddress);
    }
}
