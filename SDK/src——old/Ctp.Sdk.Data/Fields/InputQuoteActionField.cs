using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入报价操作
/// </summary>
public class InputQuoteActionField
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
    /// 报价操作引用
    /// </summary>
    public int QuoteActionRef { get; set; }
    /// <summary>
    /// 报价引用
    /// </summary>
    public string QuoteRef { get; set; } = string.Empty;
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId { get; set; }
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 报价操作编号
    /// </summary>
    public string QuoteSysId { get; set; } = string.Empty;
    /// <summary>
    /// 操作标志
    /// </summary>
    public ActionFlagType ActionFlag { get; set; }
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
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
    public InputQuoteActionField()
    {
    }

    /// <summary>
    /// 从CThostFtdcInputQuoteActionField创建InputQuoteActionField
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="field">CThostFtdcInputQuoteActionField</param>
    public InputQuoteActionField(TradeVersion tradeVersion, CThostFtdcInputQuoteActionField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        QuoteActionRef = field.QuoteActionRef;
        QuoteRef = field.QuoteRef;
        RequestId = field.RequestId;
        FrontId = field.FrontId;
        SessionId = field.SessionId;
        ExchangeId = field.ExchangeId;
        QuoteSysId = field.QuoteSysId;
        ActionFlag = field.ActionFlag;
        UserId = field.UserId;
        InvestUnitId = field.InvestUnitId;
        ClientId = field.ClientId;
        MacAddress = field.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(field.Reserve2, field.IPAddress);
        OrderMemo = field.OrderMemo;
        SessionReqSeq = field.SessionReqSeq;
    }

    /// <summary>
    /// 将当前对象映射为CThostFtdc结构体
    /// </summary>
    /// <returns>映射后的结构体</returns>
    public CThostFtdcInputQuoteActionField GetMapField()
    {
        return new CThostFtdcInputQuoteActionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            QuoteActionRef = QuoteActionRef,
            QuoteRef = QuoteRef,
            RequestId = RequestId,
            FrontId = FrontId,
            SessionId = SessionId,
            ExchangeId = ExchangeId,
            QuoteSysId = QuoteSysId,
            ActionFlag = ActionFlag,
            UserId = UserId,
            InvestUnitId = InvestUnitId,
            ClientId = ClientId,
            MacAddress = MacAddress,
            InstrumentId = InstrumentId,
            IPAddress = IPAddress,
            Reserve1 = InstrumentId,
            Reserve2 = IPAddress,
            OrderMemo = OrderMemo,
            SessionReqSeq = SessionReqSeq,
        };
    }
}
