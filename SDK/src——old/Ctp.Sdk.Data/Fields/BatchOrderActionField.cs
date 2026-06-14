using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 批量报单操作
/// </summary>
public class BatchOrderActionField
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
    /// a:已经提交
    /// b:已经接受
    /// c:已经被拒绝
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
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public BatchOrderActionField()
    {
    }

    /// <summary>
    /// 从CThostFtdcBatchOrderActionField创建BatchOrderActionField
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="batchOrderAction">批量报单操作</param>
    public BatchOrderActionField(TradeVersion tradeVersion, CThostFtdcBatchOrderActionField batchOrderAction)
    {
        BrokerId = batchOrderAction.BrokerId;
        InvestorId = batchOrderAction.InvestorId;
        OrderActionRef = batchOrderAction.OrderActionRef;
        RequestId = batchOrderAction.RequestId;
        FrontId = batchOrderAction.FrontId;
        SessionId = batchOrderAction.SessionId;
        ExchangeId = batchOrderAction.ExchangeId;
        ActionDate = batchOrderAction.ActionDate;
        ActionTime = batchOrderAction.ActionTime;
        TraderId = batchOrderAction.TraderId;
        InstallId = batchOrderAction.InstallId;
        ActionLocalId = batchOrderAction.ActionLocalId;
        ParticipantId = batchOrderAction.ParticipantId;
        ClientId = batchOrderAction.ClientId;
        BusinessUnit = batchOrderAction.BusinessUnit;
        OrderActionStatus = batchOrderAction.OrderActionStatus;
        UserId = batchOrderAction.UserId;
        StatusMsg = batchOrderAction.StatusMsg.BytesToString();
        InvestUnitId = batchOrderAction.InvestUnitId;
        MacAddress = batchOrderAction.MacAddress;
        IPAddress = tradeVersion.PropertySelected(batchOrderAction.Reserve1, batchOrderAction.IPAddress);
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns>映射字段</returns>
    public CThostFtdcBatchOrderActionField GetMapField()
    {
        return new CThostFtdcBatchOrderActionField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            OrderActionRef = OrderActionRef,
            RequestId = RequestId,
            FrontId = FrontId,
            SessionId = SessionId,
            ExchangeId = ExchangeId,
            ActionDate = ActionDate,
            ActionTime = ActionTime,
            TraderId = TraderId,
            InstallId = InstallId,
            ActionLocalId = ActionLocalId,
            ParticipantId = ParticipantId,
            ClientId = ClientId,
            BusinessUnit = BusinessUnit,
            OrderActionStatus = OrderActionStatus,
            UserId = UserId,
            InvestUnitId = InvestUnitId,
            MacAddress = MacAddress,
            IPAddress = IPAddress,
            Reserve1 = IPAddress
        };
    }
}
