using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 交易所执行宣告操作
/// </summary>
public class ExchangeExecOrderActionField
{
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
    /// 营业部编号
    /// </summary>
    public string BranchId { get; set; } = string.Empty;
    /// <summary>
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
    /// <summary>
    /// 数量
    /// </summary>
    public int Volume { get; set; }
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
    /// <summary>
    /// 合约在交易所的代码
    /// </summary>
    public string ExchangeInstId { get; set; } = string.Empty;
}
