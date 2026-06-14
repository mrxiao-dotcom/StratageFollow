using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入的报价
/// </summary>
public class InputQuoteField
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
    public HedgeFlagType AskOffsetFlag { get; set; }
    /// <summary>
    /// 买开平标志
    /// </summary>
    public HedgeFlagType BidOffsetFlag { get; set; }
    /// <summary>
    /// 卖投机套保标志
    /// </summary>
    public HedgeFlagType AskHedgeFlag { get; set; }
    /// <summary>
    /// 买投机套保标志
    /// </summary>
    public HedgeFlagType BidHedgeFlag { get; set; }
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
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 交易编码
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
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
    /// 默认构造函数
    /// </summary>
    public InputQuoteField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInputQuoteField创建InputQuoteField
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="field">CThostFtdcInputQuoteField</param>
    public InputQuoteField(TradeVersion tradeVersion, CThostFtdcInputQuoteField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        QuoteRef = field.QuoteRef;
        UserId = field.UserId;
        AskPrice = field.AskPrice;
        BidPrice = field.BidPrice;
        AskVolume = field.AskVolume;
        BidVolume = field.BidVolume;
        RequestId = field.RequestId;
        BusinessUnit = field.BusinessUnit;
        AskOffsetFlag = field.AskOffsetFlag;
        BidOffsetFlag = field.BidOffsetFlag;
        AskHedgeFlag = field.AskHedgeFlag;
        BidHedgeFlag = field.BidHedgeFlag;
        AskOrderRef = field.AskOrderRef;
        BidOrderRef = field.BidOrderRef;
        ForQuoteSysId = field.ForQuoteSysId;
        ExchangeId = field.ExchangeId;
        InvestUnitId = field.InvestUnitId;
        ClientId = field.ClientId;
        MacAddress = field.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(field.Reserve2, field.IPAddress);
        ReplaceSysId = field.ReplaceSysId;
        TimeCondition = field.TimeCondition;
        OrderMemo = field.OrderMemo;
        SessionReqSeq = field.SessionReqSeq;
    }

    /// <summary>
    /// 将当前对象映射为CThostFtdc结构体
    /// </summary>
    /// <returns>映射后的结构体</returns>
    public CThostFtdcInputQuoteField GetMapField()
    {
        return new CThostFtdcInputQuoteField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            QuoteRef = QuoteRef,
            UserId = UserId,
            AskPrice = AskPrice,
            BidPrice = BidPrice,
            AskVolume = AskVolume,
            BidVolume = BidVolume,
            RequestId = RequestId,
            BusinessUnit = BusinessUnit,
            AskOffsetFlag = AskOffsetFlag,
            BidOffsetFlag = BidOffsetFlag,
            AskHedgeFlag = AskHedgeFlag,
            BidHedgeFlag = BidHedgeFlag,
            AskOrderRef = AskOrderRef,
            BidOrderRef = BidOrderRef,
            ForQuoteSysId = ForQuoteSysId,
            ExchangeId = ExchangeId,
            InvestUnitId = InvestUnitId,
            ClientId = ClientId,
            MacAddress = MacAddress,
            InstrumentId = InstrumentId,
            IPAddress = IPAddress,
            ReplaceSysId = ReplaceSysId,
            Reserve1 = InstrumentId,
            Reserve2 = IPAddress,
            TimeCondition = TimeCondition,
            OrderMemo = OrderMemo,
            SessionReqSeq = SessionReqSeq,
        };
    }

}
