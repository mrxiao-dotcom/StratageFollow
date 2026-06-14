using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 执行宣告操作
/// </summary>
public class ExecOrderActionField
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
    /// 执行宣告操作引用
    /// </summary>
    public int ExecOrderActionRef { get; set; }
    /// <summary>
    /// 执行宣告引用
    /// </summary>
    public string ExecOrderRef { get; set; } = string.Empty;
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
    /// 执行宣告操作编号
    /// </summary>
    public string ExecOrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 操作标志
    /// </summary>
    public ActionFlagType ActionFlag { get; set; }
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
    /// 本地执行宣告编号
    /// </summary>
    public string ExecOrderLocalId { get; set; } = string.Empty;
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
    /// 执行类型
    /// </summary>
    public ActionTypeType ActionType { get; set; }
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
    /// 构造函数
    /// </summary>
    public ExecOrderActionField() { }

    /// <summary>
    /// 构造函数，根据交易版本从CThostFtdcExecOrderActionField映射数据
    /// </summary>
    /// <param name="tradeVersion">交易API版本</param>
    /// <param name="execOrderAction">CTP执行宣告操作数据</param>
    public ExecOrderActionField(TradeVersion tradeVersion, CThostFtdcExecOrderActionField execOrderAction)
    {
        BrokerId = execOrderAction.BrokerId;
        InvestorId = execOrderAction.InvestorId;
        ExecOrderActionRef = execOrderAction.ExecOrderActionRef;
        ExecOrderRef = execOrderAction.ExecOrderRef;
        RequestId = execOrderAction.RequestId;
        FrontId = execOrderAction.FrontId;
        SessionId = execOrderAction.SessionId;
        ExchangeId = execOrderAction.ExchangeId;
        ExecOrderSysId = execOrderAction.ExecOrderSysId;
        ActionFlag = execOrderAction.ActionFlag;
        ActionDate = execOrderAction.ActionDate;
        ActionTime = execOrderAction.ActionTime;
        TraderId = execOrderAction.TraderId;
        InstallId = execOrderAction.InstallId;
        ExecOrderLocalId = execOrderAction.ExecOrderLocalId;
        ActionLocalId = execOrderAction.ActionLocalId;
        ParticipantId = execOrderAction.ParticipantId;
        ClientId = execOrderAction.ClientId;
        BusinessUnit = execOrderAction.BusinessUnit;
        OrderActionStatus = execOrderAction.OrderActionStatus;
        UserId = execOrderAction.UserId;
        ActionType = execOrderAction.ActionType;
        StatusMsg = execOrderAction.StatusMsg.BytesToString();
        BranchId = execOrderAction.BranchId;
        InvestUnitId = execOrderAction.InvestUnitId;
        MacAddress = execOrderAction.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(execOrderAction.Reserve1, execOrderAction.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(execOrderAction.Reserve2, execOrderAction.IPAddress);
    }
}
