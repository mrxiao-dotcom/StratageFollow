using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 申请组合
/// </summary>
public class CombActionField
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
    /// 组合引用
    /// </summary>
    public string CombActionRef { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 买卖方向
    /// </summary>
    public DirectionType Direction { get; set; }
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// 组合指令方向
    /// </summary>
    public CombDirectionType CombDirection { get; set; }
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 本地申请组合编号
    /// </summary>
    public string ActionLocalId { get; set; } = string.Empty;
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
    /// 组合状态
    /// </summary>
    public OrderActionStatusType ActionStatus { get; set; }
    /// <summary>
    /// 报单提示序号
    /// </summary>
    public int NotifySequence { get; set; }
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 序号
    /// </summary>
    public int SequenceNo { get; set; }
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
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 组合编号
    /// </summary>
    public string ComTradeId { get; set; } = string.Empty;
    /// <summary>
    /// 营业部编号
    /// </summary>
    public string BranchId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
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
    public CombActionField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="field">组合申请</param>
    public CombActionField(TradeVersion tradeVersion, CThostFtdcCombActionField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        CombActionRef = field.CombActionRef;
        UserId = field.UserId;
        Direction = field.Direction;
        Volume = field.Volume;
        CombDirection = field.CombDirection;
        HedgeFlag = field.HedgeFlag;
        ActionLocalId = field.ActionLocalId;
        ExchangeId = field.ExchangeId;
        ParticipantId = field.ParticipantId;
        ClientId = field.ClientId;
        TraderId = field.TraderId;
        InstallId = field.InstallId;
        ActionStatus = field.ActionStatus;
        NotifySequence = field.NotifySequence;
        TradingDay = field.TradingDay;
        SettlementId = field.SettlementId;
        SequenceNo = field.SequenceNo;
        FrontId = field.FrontId;
        SessionId = field.SessionId;
        UserProductInfo = field.UserProductInfo;
        StatusMsg = field.StatusMsg.BytesToString();
        MacAddress = field.MacAddress;
        ComTradeId = field.ComTradeId;
        BranchId = field.BranchId;
        InvestUnitId = field.InvestUnitId;
        InstrumentId = tradeVersion.PropertySelected(field.Reserve1, field.InstrumentId);
        ExchangeInstId = tradeVersion.PropertySelected(field.Reserve2, field.ExchangeInstId);
        IPAddress = tradeVersion.PropertySelected(field.Reserve3, field.IPAddress);
    }
}
