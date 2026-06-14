using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易所报单
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcExchangeOrderField
{
    ///<summary>
    ///报单价格条件
    ///</summary>
    public OrderPriceTypeType OrderPriceType;
    ///<summary>
    ///买卖方向
    ///</summary>
    public DirectionType Direction;
    ///<summary>
    ///组合开平标志
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string CombOffsetFlag;
    ///<summary>
    ///组合投机套保标志
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string CombHedgeFlag;
    ///<summary>
    ///价格
    ///</summary>
    public double LimitPrice;
    ///<summary>
    ///数量
    ///</summary>
    public int VolumeTotalOriginal;
    ///<summary>
    ///有效期类型
    ///</summary>
    public TimeConditionType TimeCondition;
    ///<summary>
    ///GTD日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string GTDDate;
    ///<summary>
    ///成交量类型
    ///</summary>
    public VolumeConditionType VolumeCondition;
    ///<summary>
    ///最小成交量
    ///</summary>
    public int MinVolume;
    ///<summary>
    ///触发条件
    ///</summary>
    public ContingentConditionType ContingentCondition;
    ///<summary>
    ///止损价
    ///</summary>
    public double StopPrice;
    ///<summary>
    ///强平原因
    ///</summary>
    public ForceCloseReasonType ForceCloseReason;
    ///<summary>
    ///自动挂起标志
    ///</summary>
    public int IsAutoSuspend;
    ///<summary>
    ///业务单元
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string BusinessUnit;
    ///<summary>
    ///请求编号
    ///</summary>
    public int RequestId;
    ///<summary>
    ///本地报单编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string OrderLocalId;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///会员代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ParticipantId;
    ///<summary>
    ///客户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ClientId;
    /// <summary>
    /// 保留的无效字段(合约在交易所的代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///交易所交易员代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string TraderId;
    ///<summary>
    ///安装编号
    ///</summary>
    public int InstallId;
    ///<summary>
    ///报单提交状态
    ///</summary>
    public OrderSubmitStatusType OrderSubmitStatus;
    ///<summary>
    ///报单提示序号
    ///</summary>
    public int NotifySequence;
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///结算编号
    ///</summary>
    public int SettlementId;
    ///<summary>
    ///报单编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string OrderSysId;
    ///<summary>
    ///报单来源
    ///</summary>
    public OrderSourceType OrderSource;
    ///<summary>
    ///报单状态
    ///</summary>
    public OrderStatusType OrderStatus;
    ///<summary>
    ///报单类型
    ///</summary>
    public OrderTypeType OrderType;
    ///<summary>
    ///今成交数量
    ///</summary>
    public int VolumeTraded;
    ///<summary>
    ///剩余数量
    ///</summary>
    public int VolumeTotal;
    ///<summary>
    ///报单日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string InsertDate;
    ///<summary>
    ///委托时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string InsertTime;
    ///<summary>
    ///激活时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ActiveTime;
    ///<summary>
    ///挂起时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string SuspendTime;
    ///<summary>
    ///最后修改时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string UpdateTime;
    ///<summary>
    ///撤销时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CancelTime;
    ///<summary>
    ///最后修改交易所交易员代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string ActiveTraderId;
    ///<summary>
    ///结算会员编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ClearingPartId;
    ///<summary>
    ///序号
    ///</summary>
    public int SequenceNo;
    ///<summary>
    ///营业部编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string BranchId;
    /// <summary>
    /// 保留的无效字段(IP地址)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string Reserve2;    //6.5.1以上
    ///<summary>
    ///Mac地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string MacAddress;
    ///<summary>
    ///合约在交易所的代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ExchangeInstId;
    ///<summary>
    ///IP地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string IPAddress;
}
