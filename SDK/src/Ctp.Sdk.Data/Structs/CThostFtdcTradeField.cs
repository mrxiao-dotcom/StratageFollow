using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///成交
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTradeField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///报单引用
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string OrderRef;
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///成交编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string TradeId;
    ///<summary>
    ///买卖方向
    ///</summary>
    public DirectionType Direction;
    ///<summary>
    ///报单编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string OrderSysId;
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
    ///<summary>
    ///交易角色
    ///</summary>
    public TradingRoleType TradingRole;
    /// <summary>
    /// 保留的无效字段(合约在交易所的代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve2;    //6.5.1以上
    ///<summary>
    ///开平标志
    ///</summary>
    public OffsetFlagType OffsetFlag;
    ///<summary>
    ///投机套保标志
    ///</summary>
    public HedgeFlagType HedgeFlag;
    ///<summary>
    ///价格
    ///</summary>
    public double Price;
    ///<summary>
    ///数量
    ///</summary>
    public int Volume;
    ///<summary>
    ///成交时期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeDate;
    ///<summary>
    ///成交时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeTime;
    ///<summary>
    ///成交类型
    ///</summary>
    public TradeTypeType TradeType;
    ///<summary>
    ///成交价来源
    ///</summary>
    public PriceSourceType PriceSource;
    ///<summary>
    ///交易所交易员代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string TraderId;
    ///<summary>
    ///本地报单编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string OrderLocalId;
    ///<summary>
    ///结算会员编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ClearingPartId;
    ///<summary>
    ///业务单元
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string BusinessUnit;
    ///<summary>
    ///序号
    ///</summary>
    public int SequenceNo;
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
    ///经纪公司报单编号
    ///</summary>
    public int BrokerOrderSeq;
    ///<summary>
    ///成交来源
    ///</summary>
    public TradeSourceType TradeSource;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    ///<summary>
    ///合约在交易所的代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ExchangeInstId;
}
