using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 输入报单
/// </summary>
public class InputOrderField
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
    /// 1:任意价
    /// 2:限价
    /// 3:最优价
    /// 4:最新价
    /// 5:最新价浮动上浮1个ticks
    /// 6:最新价浮动上浮2个ticks
    /// 7:最新价浮动上浮3个ticks
    /// 8:卖一价
    /// 9:卖一价浮动上浮1个ticks
    /// A:卖一价浮动上浮2个ticks
    /// B:卖一价浮动上浮3个ticks
    /// C:买一价
    /// D:买一价浮动上浮1个ticks
    /// E:买一价浮动上浮2个ticks
    /// F:买一价浮动上浮3个ticks
    /// G:五档价
    /// </summary>
    public OrderPriceTypeType OrderPriceType { get; set; }
    /// <summary>
    /// 买卖方向
    /// 0:买
    /// 1:卖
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
    /// 1:立即完成，否则撤销
    /// 2:本节有效
    /// 3:当日有效
    /// 4:指定日期前有效
    /// 5:撤销前有效
    /// 6:集合竞价有效
    /// </summary>
    public TimeConditionType TimeCondition { get; set; }
    /// <summary>
    /// GTD日期
    /// </summary>
    public string GTDDate { get; set; } = string.Empty;
    /// <summary>
    /// 成交量类型
    /// 1:任何数量
    /// 2:最小数量
    /// 3:全部数量
    /// </summary>
    public VolumeConditionType VolumeCondition { get; set; }
    /// <summary>
    /// 最小成交量
    /// </summary>
    public int MinVolume { get; set; }
    /// <summary>
    /// 触发条件
    /// 1:立即
    /// 2:止损
    /// 3:止赢
    /// 4:预埋单
    /// 5:最新价大于条件价
    /// 6:最新价大于等于条件价
    /// 7:最新价小于条件价
    /// 8:最新价小于等于条件价
    /// 9:卖一价大于条件价
    /// A:卖一价大于等于条件价
    /// B:卖一价小于条件价
    /// C:卖一价小于等于条件价
    /// D:买一价大于条件价
    /// E:买一价大于等于条件价
    /// F:买一价小于条件价
    /// H:买一价小于等于条件价
    /// </summary>
    public ContingentConditionType ContingentCondition { get; set; }
    /// <summary>
    /// 止损价
    /// </summary>
    public double StopPrice { get; set; }
    /// <summary>
    /// 强平原因
    /// 0:非强平
    /// 1:资金不足
    /// 2:客户超仓
    /// 3:会员超仓
    /// 4:持仓非整数倍
    /// 5:违规
    /// 6:其它
    /// 7:自然人临近交割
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
    public OffsetFlagType[] GetCombOffsetFlag()
    {
        return CombOffsetFlag.ToMapOffsetFlags();
    }
    /// <summary>
    /// 开平组合的第一个数据
    /// </summary>
    public OffsetFlagType GetFirstOffsetFlag() => GetCombOffsetFlag()[0];

    /// <summary>
    /// 组合投机套保标志
    /// </summary>
    public HedgeFlagType[] GetCombHedgeFlag()
    {
        return CombHedgeFlag.ToMapHedgeFlags();
    }

    /// <summary>
    /// 组合投机套保标志第一个数据
    /// </summary>
    /// <returns></returns>
    public HedgeFlagType GetFirstHedgeFlag() => GetCombHedgeFlag()[0];

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcInputOrderField GetMapField()
    {
        return new CThostFtdcInputOrderField
        {
            BrokerId = BrokerId,
            InvestorId = InvestorId,
            OrderRef = OrderRef,
            UserId = UserId,
            OrderPriceType = OrderPriceType,
            Direction = Direction,
            CombOffsetFlag = CombOffsetFlag,
            CombHedgeFlag = CombHedgeFlag,
            LimitPrice = LimitPrice,
            VolumeTotalOriginal = VolumeTotalOriginal,
            TimeCondition = TimeCondition,
            GTDDate = GTDDate,
            VolumeCondition = VolumeCondition,
            MinVolume = MinVolume,
            ContingentCondition = ContingentCondition,
            StopPrice = StopPrice,
            ForceCloseReason = ForceCloseReason,
            IsAutoSuspend = IsAutoSuspend,
            BusinessUnit = BusinessUnit,
            RequestId = RequestId,
            UserForceClose = UserForceClose,
            IsSwapOrder = IsSwapOrder,
            ExchangeId = ExchangeId,
            InvestUnitId = InvestUnitId,
            AccountId = AccountId,
            CurrencyId = CurrencyId,
            ClientId = ClientId,
            MacAddress = MacAddress,
            Reserve1 = InstrumentId,
            InstrumentId = InstrumentId,
            IPAddress = IPAddress,
            Reserve2 = IPAddress,
            OrderMemo = OrderMemo,
            SessionReqSeq = SessionReqSeq
        };
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    public InputOrderField() { }

    /// <summary>
    /// 构造函数, 转换补全数据
    /// </summary>
    /// <param name="tradeVersion"></param>
    /// <param name="inputOrder"></param>
    public InputOrderField(TradeVersion tradeVersion, CThostFtdcInputOrderField inputOrder)
    {
        BrokerId = inputOrder.BrokerId;
        InvestorId = inputOrder.InvestorId;
        OrderRef = inputOrder.OrderRef;
        UserId = inputOrder.UserId;
        OrderPriceType = inputOrder.OrderPriceType;
        Direction = inputOrder.Direction;
        CombOffsetFlag = inputOrder.CombOffsetFlag;
        CombHedgeFlag = inputOrder.CombHedgeFlag;
        LimitPrice = inputOrder.LimitPrice;
        VolumeTotalOriginal = inputOrder.VolumeTotalOriginal;
        TimeCondition = inputOrder.TimeCondition;
        GTDDate = inputOrder.GTDDate;
        VolumeCondition = inputOrder.VolumeCondition;
        MinVolume = inputOrder.MinVolume;
        ContingentCondition = inputOrder.ContingentCondition;
        StopPrice = inputOrder.StopPrice;
        ForceCloseReason = inputOrder.ForceCloseReason;
        IsAutoSuspend = inputOrder.IsAutoSuspend;
        BusinessUnit = inputOrder.BusinessUnit;
        RequestId = inputOrder.RequestId;
        UserForceClose = inputOrder.UserForceClose;
        IsSwapOrder = inputOrder.IsSwapOrder;
        ExchangeId = inputOrder.ExchangeId;
        InvestUnitId = inputOrder.InvestUnitId;
        AccountId = inputOrder.AccountId;
        CurrencyId = inputOrder.CurrencyId;
        ClientId = inputOrder.ClientId;
        MacAddress = inputOrder.MacAddress;
        InstrumentId = tradeVersion.PropertySelected(inputOrder.Reserve1, inputOrder.InstrumentId);
        IPAddress = tradeVersion.PropertySelected(inputOrder.Reserve2, inputOrder.IPAddress);
    }
}
