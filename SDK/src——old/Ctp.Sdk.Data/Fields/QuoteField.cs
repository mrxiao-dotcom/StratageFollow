using Ctp.Sdk.Data.Enums;

using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 报价
/// </summary>
public class QuoteField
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
    /// 报价引用
    /// </summary>
    public string QuoteRef { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 卖价格
    /// </summary>
    public double AskPrice { get; set; }
    /// <summary>
    /// 买价格
    /// </summary>
    public double BidPrice { get; set; }
    /// <summary>
    /// 卖数量
    /// </summary>
    public int AskVolume { get; set; }
    /// <summary>
    /// 买数量
    /// </summary>
    public int BidVolume { get; set; }
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 业务单元
    /// </summary>
    public string BusinessUnit { get; set; } = string.Empty;
    /// <summary>
    /// 卖开平标志
    /// </summary>
    public OffsetFlagType AskOffsetFlag { get; set; }
    /// <summary>
    /// 买开平标志
    /// </summary>
    public OffsetFlagType BidOffsetFlag { get; set; }
    /// <summary>
    /// 卖投机套保标志
    /// </summary>
    public HedgeFlagType AskHedgeFlag { get; set; }
    /// <summary>
    /// 买投机套保标志
    /// </summary>
    public HedgeFlagType BidHedgeFlag { get; set; }
    /// <summary>
    /// 本地报价编号
    /// </summary>
    public string QuoteLocalId { get; set; } = string.Empty;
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
    /// 报价提示序号
    /// </summary>
    public int NotifySequence { get; set; }
    /// <summary>
    /// 报价提交状态
    /// </summary>
    public OrderSubmitStatusType OrderSubmitStatus { get; set; }
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 报价编号
    /// </summary>
    public string QuoteSysId { get; set; } = string.Empty;
    /// <summary>
    /// 报单日期
    /// </summary>
    public string InsertDate { get; set; } = string.Empty;
    /// <summary>
    /// 插入时间
    /// </summary>
    public string InsertTime { get; set; } = string.Empty;
    /// <summary>
    /// 撤销时间
    /// </summary>
    public string CancelTime { get; set; } = string.Empty;
    /// <summary>
    /// 报价状态
    /// </summary>
    public ForQuoteStatusType QuoteStatus { get; set; }
    /// <summary>
    /// 结算会员编号
    /// </summary>
    public string ClearingPartId { get; set; } = string.Empty;
    /// <summary>
    /// 序号
    /// </summary>
    public int SequenceNo { get; set; }
    /// <summary>
    /// 卖方报单编号
    /// </summary>
    public string AskOrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 买方报单编号
    /// </summary>
    public string BidOrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 用户端产品信息
    /// </summary>
    public string UserProductInfo { get; set; } = string.Empty;
    /// <summary>
    /// 状态信息
    /// </summary>
    public string StatusMsg { get; set; } = string.Empty;
    /// <summary>
    /// 操作用户代码
    /// </summary>
    public string ActiveUserId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司报价编号
    /// </summary>
    public int BrokerQuoteSeq { get; set; }
    /// <summary>
    /// 衍生卖报单引用
    /// </summary>
    public string AskOrderRef { get; set; } = string.Empty;
    /// <summary>
    /// 衍生买报单引用
    /// </summary>
    public string BidOrderRef { get; set; } = string.Empty;
    /// <summary>
    /// 应价编号
    /// </summary>
    public string ForQuoteSysId { get; set; } = string.Empty;
    /// <summary>
    /// 营业部编号
    /// </summary>
    public string BranchId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 资金账号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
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
    /// 被顶单编号
    /// </summary>
    public string ReplaceSysId { get; set; } = string.Empty;

    /// <summary>
    /// 有效期类型
    /// </summary>
	public TimeConditionType TimeCondition { get; set; }

    /// <summary>
    /// 报单回显字段
    /// </summary>
    public string OrderMemo { get; set; } = string.Empty;

    /// <summary>
    /// session上请求计数 api自动维护
    /// </summary>
    public int SessionReqSeq { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public QuoteField()
    {
    }
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="quote"></param>
    public QuoteField(TradeVersion tradeVersion, CThostFtdcQuoteField quote)
    {
        BrokerId = quote.BrokerId;
        InvestorId = quote.InvestorId;
        QuoteRef = quote.QuoteRef;
        UserId = quote.UserId;
        AskPrice = quote.AskPrice;
        BidPrice = quote.BidPrice;
        AskVolume = quote.AskVolume;
        BidVolume = quote.BidVolume;
        RequestId = quote.RequestId;
        BusinessUnit = quote.BusinessUnit;
        AskOffsetFlag = quote.AskOffsetFlag;
        BidOffsetFlag = quote.BidOffsetFlag;
        AskHedgeFlag = quote.AskHedgeFlag;
        BidHedgeFlag = quote.BidHedgeFlag;
        QuoteLocalId = quote.QuoteLocalId;
        ExchangeId = quote.ExchangeId;
        ParticipantId = quote.ParticipantId;
        ClientId = quote.ClientId;
        TraderId = quote.TraderId;
        InstallId = quote.InstallId;
        NotifySequence = quote.NotifySequence;
        OrderSubmitStatus = quote.OrderSubmitStatus;
        TradingDay = quote.TradingDay;
        SettlementId = quote.SettlementId;
        QuoteSysId = quote.QuoteSysId;
        InsertDate = quote.InsertDate;
        InsertTime = quote.InsertTime;
        CancelTime = quote.CancelTime;
        QuoteStatus = quote.QuoteStatus;
        ClearingPartId = quote.ClearingPartId;
        SequenceNo = quote.SequenceNo;
        AskOrderSysId = quote.AskOrderSysId;
        BidOrderSysId = quote.BidOrderSysId;
        FrontId = quote.FrontId;
        SessionId = quote.SessionId;
        UserProductInfo = quote.UserProductInfo;
        StatusMsg = quote.StatusMsg.BytesToString();
        ActiveUserId = quote.ActiveUserId;
        BrokerQuoteSeq = quote.BrokerQuoteSeq;
        AskOrderRef = quote.AskOrderRef;
        BidOrderRef = quote.BidOrderRef;
        ForQuoteSysId = quote.ForQuoteSysId;
        BranchId = quote.BranchId;
        InvestUnitId = quote.InvestUnitId;
        AccountId = quote.AccountId;
        CurrencyId = quote.CurrencyId;
        MacAddress = quote.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(quote.Reserve1, quote.InstrumentId);
        ExchangeInstId = tradeVersion.PropertySelected(quote.Reserve2, quote.ExchangeInstId);
        IPAddress = tradeVersion.PropertySelected(quote.Reserve3, quote.IPAddress);
        ReplaceSysId = quote.ReplaceSysId;
        TimeCondition = quote.TimeCondition;
        OrderMemo = quote.OrderMemo;
        SessionReqSeq = quote.SessionReqSeq;
    }
}
