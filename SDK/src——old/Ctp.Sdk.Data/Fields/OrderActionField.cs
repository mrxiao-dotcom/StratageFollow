using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 报单操作
/// </summary>
public class OrderActionField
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
    /// 操作日期
    /// </summary>
    public string ActionDate { get; set; } = string.Empty;
    /// <summary>
    /// 操作时间
    /// </summary>
    public string ActionTime { get; set; } = string.Empty;
    /// <summary>
    /// 交易所交易员代码
    /// </summary>
    public string TraderId { get; set; } = string.Empty;
    /// <summary>
    /// 安装编号
    /// </summary>
    public int InstallId { get; set; }
    /// <summary>
    /// 本地报单编号
    /// </summary>
    public string OrderLocalId { get; set; } = string.Empty;
    /// <summary>
    /// 操作本地编号
    /// </summary>
    public string ActionLocalId { get; set; } = string.Empty;
    /// <summary>
    /// 会员代码
    /// </summary>
    public string ParticipantId { get; set; } = string.Empty;
    /// <summary>
    /// 客户代码
    /// </summary>
    public string ClientId { get; set; } = string.Empty;
    /// <summary>
    /// 业务单元
    /// </summary>
    public string BusinessUnit { get; set; } = string.Empty;
    /// <summary>
    /// 报单操作状态
    /// </summary>
    public OrderActionStatusType OrderActionStatus { get; set; }
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 状态信息
    /// </summary>
    public string StatusMsg { get; set; } = string.Empty;
    /// <summary>
    /// 营业部编号
    /// </summary>
    public string BranchId { get; set; } = string.Empty;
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
    public OrderActionField() { }

    /// <summary>
    /// 构造函数, 转换补全数据
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="orderAction"></param>
    public OrderActionField(TradeVersion tradeVersion, CThostFtdcOrderActionField orderAction)
    {
        BrokerId = orderAction.BrokerId;
        InvestorId = orderAction.InvestorId;
        OrderActionRef = orderAction.OrderActionRef;
        OrderRef = orderAction.OrderRef;
        RequestId = orderAction.RequestId;
        FrontId = orderAction.FrontId;
        SessionId = orderAction.SessionId;
        ExchangeId = orderAction.ExchangeId;
        OrderSysId = orderAction.OrderSysId;
        ActionFlag = orderAction.ActionFlag;
        LimitPrice = orderAction.LimitPrice;
        VolumeChange = orderAction.VolumeChange;
        ActionDate = orderAction.ActionDate;
        ActionTime = orderAction.ActionTime;
        TraderId = orderAction.TraderId;
        InstallId = orderAction.InstallId;
        OrderLocalId = orderAction.OrderLocalId;
        ActionLocalId = orderAction.ActionLocalId;
        ParticipantId = orderAction.ParticipantId;
        ClientId = orderAction.ClientId;
        BusinessUnit = orderAction.BusinessUnit;
        OrderActionStatus = orderAction.OrderActionStatus;
        UserId = orderAction.UserId;
        StatusMsg = orderAction.StatusMsg.BytesToString();
        BranchId = orderAction.BranchId;
        InvestUnitId = orderAction.InvestUnitId;
        MacAddress = orderAction.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(orderAction.Reserve1, orderAction.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(orderAction.Reserve2, orderAction.IPAddress);
        OrderMemo = orderAction.OrderMemo;
        SessionReqSeq = orderAction.SessionReqSeq;
    }
}
