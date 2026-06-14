using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 错误报单操作
/// </summary>
public class ErrOrderActionField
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
    /// 错误代码
    /// </summary>
    public int ErrorId { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;
    /// <summary>
    /// 合约代码
    /// </summary>
    public string InstrumentId { get; set; } = string.Empty;
    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; } = string.Empty;
}
