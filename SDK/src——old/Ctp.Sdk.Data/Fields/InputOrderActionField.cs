using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入报单操作
/// </summary>
public class InputOrderActionField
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
    /// 报单操作引用
    /// </summary>
    public int OrderActionRef { get; set; }
    /// <summary>
    /// 报单引用
    /// </summary>
    public string OrderRef { get; set; } = string.Empty;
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
    /// 报单编号
    /// </summary>
    public string OrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 操作标志
    /// </summary>
    public ActionFlagType ActionFlag { get; set; }
    /// <summary>
    /// 价格
    /// </summary>
    public double LimitPrice { get; set; }
    /// <summary>
    /// 数量变化
    /// </summary>
    public int VolumeChange { get; set; }
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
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
    /// 构造函数
    /// </summary>
    public InputOrderActionField() { }

    /// <summary>
    /// 构造函数, 转换补全数据
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="inputOrderAction"></param>
    public InputOrderActionField(TradeVersion tradeVersion, CThostFtdcInputOrderActionField inputOrderAction)
    {
        BrokerId = inputOrderAction.BrokerId;
        InvestorId = inputOrderAction.InvestorId;
        OrderActionRef = inputOrderAction.OrderActionRef;
        OrderRef = inputOrderAction.OrderRef;
        RequestId = inputOrderAction.RequestId;
        FrontId = inputOrderAction.FrontId;
        SessionId = inputOrderAction.SessionId;
        ExchangeId = inputOrderAction.ExchangeId;
        OrderSysId = inputOrderAction.OrderSysId;
        ActionFlag = inputOrderAction.ActionFlag;
        LimitPrice = inputOrderAction.LimitPrice;
        VolumeChange = inputOrderAction.VolumeChange;
        UserId = inputOrderAction.UserId;
        InvestUnitId = inputOrderAction.InvestUnitId;
        MacAddress = inputOrderAction.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(inputOrderAction.Reserve1, inputOrderAction.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(inputOrderAction.Reserve2, inputOrderAction.IPAddress);
        OrderMemo = inputOrderAction.OrderMemo;
        SessionReqSeq = inputOrderAction.SessionReqSeq;
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>映射字段</returns>
    public CThostFtdcInputOrderActionField GetMapField()
    {
        return new CThostFtdcInputOrderActionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            OrderActionRef = OrderActionRef,
            OrderRef = OrderRef,
            RequestId = RequestId,
            FrontId = FrontId,
            SessionId = SessionId,
            ExchangeId = ExchangeId,
            OrderSysId = OrderSysId,
            ActionFlag = ActionFlag,
            LimitPrice = LimitPrice,
            VolumeChange = VolumeChange,
            UserId = UserId,
            InvestUnitId = InvestUnitId,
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
