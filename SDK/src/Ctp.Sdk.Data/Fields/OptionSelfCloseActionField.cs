using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 期权自对冲操作
/// </summary>
public class OptionSelfCloseActionField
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
    /// 期权自对冲操作引用
    /// </summary>
    public int OptionSelfCloseActionRef { get; set; }
    /// <summary>
    /// 期权自对冲引用
    /// </summary>
    public string OptionSelfCloseRef { get; set; } = string.Empty;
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
    /// 期权自对冲操作编号
    /// </summary>
    public string OptionSelfCloseSysId { get; set; } = string.Empty;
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
    /// 本地期权自对冲编号
    /// </summary>
    public string OptionSelfCloseLocalId { get; set; } = string.Empty;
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
    /// 初始化期权自对冲操作实例
    /// </summary>
    public OptionSelfCloseActionField()
    {
    }

    /// <summary>
    /// 从CThostFtdcOptionSelfCloseActionField创建期权自对冲操作实例
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="optionSelfCloseAction">CTP期权自对冲操作数据</param>
    public OptionSelfCloseActionField(TradeVersion tradeVersion, CThostFtdcOptionSelfCloseActionField optionSelfCloseAction)
    {
        BrokerId = optionSelfCloseAction.BrokerId;
        InvestorId = optionSelfCloseAction.InvestorId;
        OptionSelfCloseActionRef = optionSelfCloseAction.OptionSelfCloseActionRef;
        OptionSelfCloseRef = optionSelfCloseAction.OptionSelfCloseRef;
        RequestId = optionSelfCloseAction.RequestId;
        FrontId = optionSelfCloseAction.FrontId;
        SessionId = optionSelfCloseAction.SessionId;
        ExchangeId = optionSelfCloseAction.ExchangeId;
        OptionSelfCloseSysId = optionSelfCloseAction.OptionSelfCloseSysId;
        ActionFlag = optionSelfCloseAction.ActionFlag;
        ActionDate = optionSelfCloseAction.ActionDate;
        ActionTime = optionSelfCloseAction.ActionTime;
        TraderId = optionSelfCloseAction.TraderId;
        InstallId = optionSelfCloseAction.InstallId;
        OptionSelfCloseLocalId = optionSelfCloseAction.OptionSelfCloseLocalId;
        ActionLocalId = optionSelfCloseAction.ActionLocalId;
        ParticipantId = optionSelfCloseAction.ParticipantId;
        ClientId = optionSelfCloseAction.ClientId;
        BusinessUnit = optionSelfCloseAction.BusinessUnit;
        OrderActionStatus = optionSelfCloseAction.OrderActionStatus;
        UserId = optionSelfCloseAction.UserId;
        StatusMsg = optionSelfCloseAction.StatusMsg.BytesToString();
        BranchId = optionSelfCloseAction.BranchId;
        InvestUnitId = optionSelfCloseAction.InvestUnitId;
        MacAddress = optionSelfCloseAction.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(optionSelfCloseAction.Reserve1, optionSelfCloseAction.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(optionSelfCloseAction.Reserve2, optionSelfCloseAction.IPAddress);
    }
}
