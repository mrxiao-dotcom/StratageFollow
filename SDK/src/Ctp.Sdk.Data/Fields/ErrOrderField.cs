using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 错误报单
/// </summary>
public class ErrOrderField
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
    /// 报单引用
    /// </summary>
    public string OrderRef { get; set; } = string.Empty;
    /// <summary>
    /// 用户代码
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// 报单价格条件
    /// </summary>
    public OrderPriceTypeType OrderPriceType { get; set; }
    /// <summary>
    /// 买卖方向
    /// </summary>
    public DirectionType Direction { get; set; }
    /// <summary>
    /// 组合开平标志
    /// </summary>
    public string CombOffsetFlag { get; set; } = string.Empty;
    /// <summary>
    /// 组合投机套保标志
    /// </summary>
    public string CombHedgeFlag { get; set; } = string.Empty;
    /// <summary>
    /// 价格
    /// </summary>
    public double LimitPrice { get; set; }
    /// <summary>
    /// 数量
    /// </summary>
    public int VolumeTotalOriginal { get; set; }
    /// <summary>
    /// 有效期类型
    /// </summary>
    public TimeConditionType TimeCondition { get; set; }
    /// <summary>
    /// GTD日期
    /// </summary>
    public string GTDDate { get; set; } = string.Empty;
    /// <summary>
    /// 成交量类型
    /// </summary>
    public VolumeConditionType VolumeCondition { get; set; }
    /// <summary>
    /// 最小成交量
    /// </summary>
    public int MinVolume { get; set; }
    /// <summary>
    /// 触发条件
    /// </summary>
    public ContingentConditionType ContingentCondition { get; set; }
    /// <summary>
    /// 止损价
    /// </summary>
    public double StopPrice { get; set; }
    /// <summary>
    /// 强平原因
    /// </summary>
    public ForceCloseReasonType ForceCloseReason { get; set; }
    /// <summary>
    /// 自动挂起标志
    /// </summary>
    public int IsAutoSuspend { get; set; }
    /// <summary>
    /// 业务单元
    /// </summary>
    public string BusinessUnit { get; set; } = string.Empty;
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId { get; set; }
    /// <summary>
    /// 用户强评标志
    /// </summary>
    public int UserForceClose { get; set; }
    /// <summary>
    /// 错误代码
    /// </summary>
    public int ErrorId { get; set; }
    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMsg { get; set; } = string.Empty;
    /// <summary>
    /// 互换单标志
    /// </summary>
    public int IsSwapOrder { get; set; }
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 资金账号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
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
}
