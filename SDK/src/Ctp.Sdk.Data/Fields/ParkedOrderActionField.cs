using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入预埋单操作
/// </summary>
public class ParkedOrderActionField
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
    /// 0:删除
    /// 3:修改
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
    /// 预埋撤单单编号
    /// </summary>
    public string ParkedOrderActionId { get; set; } = string.Empty;
    /// <summary>
    /// 用户类型
    /// </summary>
    public UserTypeType UserType { get; set; }
    /// <summary>
    /// 预埋撤单状态
    /// </summary>
    public ParkedOrderStatusType Status { get; set; }
    /// <summary>
    /// 错误代码
    /// </summary>
    public int ErrorId { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;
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
    /// 构造函数
    /// </summary>
    public ParkedOrderActionField()
    {
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="parkedOrderAction">输入预埋单操作</param>
    public ParkedOrderActionField(TradeVersion tradeVersion, CThostFtdcParkedOrderActionField parkedOrderAction)
    {
        BrokerId = parkedOrderAction.BrokerId;
        InvestorId = parkedOrderAction.InvestorId;
        OrderActionRef = parkedOrderAction.OrderActionRef;
        OrderRef = parkedOrderAction.OrderRef;
        RequestId = parkedOrderAction.RequestId;
        FrontId = parkedOrderAction.FrontId;
        SessionId = parkedOrderAction.SessionId;
        ExchangeId = parkedOrderAction.ExchangeId;
        OrderSysId = parkedOrderAction.OrderSysId;
        ActionFlag = parkedOrderAction.ActionFlag;
        LimitPrice = parkedOrderAction.LimitPrice;
        VolumeChange = parkedOrderAction.VolumeChange;
        UserId = parkedOrderAction.UserId;
        ParkedOrderActionId = parkedOrderAction.ParkedOrderActionId;
        UserType = parkedOrderAction.UserType;
        Status = parkedOrderAction.Status;
        ErrorId = parkedOrderAction.ErrorId;
        ErrorMsg = parkedOrderAction.ErrorMsg.BytesToString();
        InvestUnitId = parkedOrderAction.InvestUnitId;
        MacAddress = parkedOrderAction.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(parkedOrderAction.Reserve1, parkedOrderAction.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(parkedOrderAction.Reserve2, parkedOrderAction.IPAddress);
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>输入预埋单操作</returns>
    public CThostFtdcParkedOrderActionField GetMapField()
    {
        return new CThostFtdcParkedOrderActionField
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
            ParkedOrderActionId = ParkedOrderActionId,
            UserType = UserType,
            Status = Status,
            ErrorId = ErrorId,
            InvestUnitId = InvestUnitId,
            MacAddress = MacAddress,
            InstrumentId = InstrumentId,
            IPAddress = IPAddress,
            Reserve1 = InstrumentId,
            Reserve2 = IPAddress
        };
    }
}
