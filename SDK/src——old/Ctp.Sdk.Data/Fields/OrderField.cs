using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 报单
/// </summary>
public class OrderField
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
    /// 本地报单编号
    /// </summary>
    public string OrderLocalId { get; set; } = string.Empty;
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
    /// 报单提交状态
    /// </summary>
    public OrderSubmitStatusType OrderSubmitStatus { get; set; }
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
    /// 报单编号
    /// </summary>
    public string OrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 报单来源
    /// </summary>
    public OrderSourceType OrderSource { get; set; }
    /// <summary>
    /// 报单状态
    /// </summary>
    public OrderStatusType OrderStatus { get; set; }
    /// <summary>
    /// 报单类型
    /// </summary>
    public OrderTypeType OrderType { get; set; }
    /// <summary>
    /// 今成交数量
    /// </summary>
    public int VolumeTraded { get; set; }
    /// <summary>
    /// 剩余数量
    /// </summary>
    public int VolumeTotal { get; set; }
    /// <summary>
    /// 报单日期
    /// </summary>
    public string InsertDate { get; set; } = string.Empty;
    /// <summary>
    /// 委托时间
    /// </summary>
    public string InsertTime { get; set; } = string.Empty;
    /// <summary>
    /// 激活时间
    /// </summary>
    public string ActiveTime { get; set; } = string.Empty;
    /// <summary>
    /// 挂起时间
    /// </summary>
    public string SuspendTime { get; set; } = string.Empty;
    /// <summary>
    /// 最后修改时间
    /// </summary>
    public string UpdateTime { get; set; } = string.Empty;
    /// <summary>
    /// 撤销时间
    /// </summary>
    public string CancelTime { get; set; } = string.Empty;
    /// <summary>
    /// 最后修改交易所交易员代码
    /// </summary>
    public string ActiveTraderId { get; set; } = string.Empty;
    /// <summary>
    /// 结算会员编号
    /// </summary>
    public string ClearingPartId { get; set; } = string.Empty;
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
    /// 用户强评标志
    /// </summary>
    public int UserForceClose { get; set; }
    /// <summary>
    /// 操作用户代码
    /// </summary>
    public string ActiveUserId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司报单编号
    /// </summary>
    public int BrokerOrderSeq { get; set; }
    /// <summary>
    /// 相关报单
    /// </summary>
    public string RelativeOrderSysId { get; set; } = string.Empty;
    /// <summary>
    /// 郑商所成交数量
    /// </summary>
    public int ZCETotalTradedVolume { get; set; }
    /// <summary>
    /// 互换单标志
    /// </summary>
    public int IsSwapOrder { get; set; }
    /// <summary>
    /// 营业部编号
    /// </summary>
    public string BranchId { get; set; } = string.Empty;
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
    /// Mac地址
    /// </summary>
    public string MacAddress { get; set; } = string.Empty;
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
    /// 报单回显字段
    /// </summary>
    public string OrderMemo { get; set; } = string.Empty;

    /// <summary>
    /// session上请求计数 api自动维护
    /// </summary>
    public int SessionReqSeq { get; set; }

    /// <summary>
    /// 组合开平标志
    /// </summary>
    public OffsetFlagType[] GetCombOffsetFlag() => CombOffsetFlag.ToMapOffsetFlags();

    /// <summary>
    /// 设置组合开平标志
    /// </summary>
    /// <param name="combOffsetFlag"></param>
    public void SetCombOffsetFlag(params OffsetFlagType[] combOffsetFlag)
    {
        CombOffsetFlag = combOffsetFlag.ToMapString();
    }
    /// <summary>
    /// 开平组合的第一个数据
    /// </summary>
    public OffsetFlagType GetFirstOffsetFlag() => GetCombOffsetFlag()[0];

    /// <summary>
    /// 组合投机套保标志
    /// </summary>
    public HedgeFlagType[] GetCombHedgeFlag() => CombHedgeFlag.ToMapHedgeFlags();

    /// <summary>
    /// 设置组合投机套保标志
    /// </summary>
    /// <param name="combHedgeFlag"></param>
    public void SetCombHedgeFlag(params HedgeFlagType[] combHedgeFlag)
    {
        CombHedgeFlag = combHedgeFlag.ToMapString();
    }

    /// <summary>
    /// 组合投机套保标志第一个数据
    /// </summary>
    /// <returns></returns>
    public HedgeFlagType GetFirstHedgeFlag() => GetCombHedgeFlag()[0];

    /// <summary>
    /// 获取OrderRef和会话组成的KEY
    /// </summary>
    /// <returns></returns>
    public string GetRefKey()
    {
        return $"{OrderRef}{FrontId}{SessionId}";
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    public OrderField() { }

    /// <summary>
    /// 构造函数, 转换补全数据
    /// </summary>
    /// <param name="tradeVersion">交易版本</param>
    /// <param name="order">报单数据</param>
    public OrderField(TradeVersion tradeVersion, CThostFtdcOrderField order)
    {
        BrokerId = order.BrokerId;
        InvestorId = order.InvestorId;
        OrderRef = order.OrderRef;
        UserId = order.UserId;
        OrderPriceType = order.OrderPriceType;
        Direction = order.Direction;
        CombOffsetFlag = order.CombOffsetFlag;
        CombHedgeFlag = order.CombHedgeFlag;
        LimitPrice = order.LimitPrice;
        VolumeTotalOriginal = order.VolumeTotalOriginal;
        TimeCondition = order.TimeCondition;
        GTDDate = order.GTDDate;
        VolumeCondition = order.VolumeCondition;
        MinVolume = order.MinVolume;
        ContingentCondition = order.ContingentCondition;
        StopPrice = order.StopPrice;
        ForceCloseReason = order.ForceCloseReason;
        IsAutoSuspend = order.IsAutoSuspend;
        BusinessUnit = order.BusinessUnit;
        RequestId = order.RequestId;
        OrderLocalId = order.OrderLocalId;
        ExchangeId = order.ExchangeId;
        ParticipantId = order.ParticipantId;
        ClientId = order.ClientId;
        TraderId = order.TraderId;
        InstallId = order.InstallId;
        OrderSubmitStatus = order.OrderSubmitStatus;
        NotifySequence = order.NotifySequence;
        TradingDay = order.TradingDay;
        SettlementId = order.SettlementId;
        OrderSysId = order.OrderSysId;
        OrderSource = order.OrderSource;
        OrderStatus = order.OrderStatus;
        OrderType = order.OrderType;
        VolumeTraded = order.VolumeTraded;
        VolumeTotal = order.VolumeTotal;
        InsertDate = order.InsertDate;
        InsertTime = order.InsertTime;
        ActiveTime = order.ActiveTime;
        SuspendTime = order.SuspendTime;
        UpdateTime = order.UpdateTime;
        CancelTime = order.CancelTime;
        ActiveTraderId = order.ActiveTraderId;
        ClearingPartId = order.ClearingPartId;
        SequenceNo = order.SequenceNo;
        FrontId = order.FrontId;
        SessionId = order.SessionId;
        UserProductInfo = order.UserProductInfo;
        StatusMsg = order.StatusMsg.BytesToString();
        UserForceClose = order.UserForceClose;
        ActiveUserId = order.ActiveUserId;
        BrokerOrderSeq = order.BrokerOrderSeq;
        RelativeOrderSysId = order.RelativeOrderSysId;
        ZCETotalTradedVolume = order.ZCETotalTradedVolume;
        IsSwapOrder = order.IsSwapOrder;
        BranchId = order.BranchId;
        InvestUnitId = order.InvestUnitId;
        AccountId = order.AccountId;
        CurrencyId = order.CurrencyId;
        MacAddress = order.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(order.Reserve1, order.InstrumentId);
        ExchangeInstId = tradeVersion.PropertySelected(order.Reserve2, order.ExchangeInstId);
        IPAddress = tradeVersion.PropertySelected(order.Reserve3, order.IPAddress);
        OrderMemo = order.OrderMemo;
        SessionReqSeq = order.SessionReqSeq;
    }
}
