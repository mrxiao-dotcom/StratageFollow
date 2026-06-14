using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

///<summary>
///预埋单
///</summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcParkedOrderField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;

    /// <summary>
    /// 投资者代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    /// <summary>
    /// 报单引用
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string OrderRef;

    /// <summary>
    /// 用户代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;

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
    public OrderPriceTypeType OrderPriceType;

    /// <summary>
    /// 买卖方向
    /// 0:买
    /// 1:卖
    /// </summary>
    public DirectionType Direction;

    /// <summary>
    /// 组合开平标志
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string CombOffsetFlag;

    /// <summary>
    /// 组合投机套保标志
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string CombHedgeFlag;

    /// <summary>
    /// 价格
    /// </summary>
    public double LimitPrice;

    /// <summary>
    /// 数量
    /// </summary>
    public int VolumeTotalOriginal;

    /// <summary>
    /// 有效期类型
    /// 1:立即完成，否则撤销
    /// 2:本节有效
    /// 3:当日有效
    /// 4:指定日期前有效
    /// 5:撤销前有效
    /// 6:集合竞价有效
    /// </summary>
    public TimeConditionType TimeCondition;

    /// <summary>
    /// GTD日期
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string GTDDate;

    /// <summary>
    /// 成交量类型
    /// 1:任何数量
    /// 2:最小数量
    /// 3:全部数量
    /// </summary>
    public VolumeConditionType VolumeCondition;

    /// <summary>
    /// 最小成交量
    /// </summary>
    public int MinVolume;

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
    public ContingentConditionType ContingentCondition;

    /// <summary>
    /// 止损价
    /// </summary>
    public double StopPrice;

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
    public ForceCloseReasonType ForceCloseReason;

    /// <summary>
    /// 自动挂起标志
    /// </summary>
    public int IsAutoSuspend;

    /// <summary>
    /// 业务单元
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string BusinessUnit;

    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId;

    /// <summary>
    /// 用户强评标志
    /// </summary>
    public int UserForceClose;

    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;

    /// <summary>
    /// 预埋报单编号
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string ParkedOrderId;

    /// <summary>
    /// 用户类型
    /// 0:投资者
    /// 1:操作员
    /// 2:管理员
    /// </summary>
    public UserTypeType UserType;

    /// <summary>
    /// 预埋单状态
    /// 1:未发送
    /// 2:已发送
    /// 3:已删除
    /// </summary>
    public ParkedOrderStatusType Status;

    /// <summary>
    /// 错误代码
    /// </summary>
    public int ErrorId;

    /// <summary>
    /// 错误信息
    /// </summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 81)]
    public byte[] ErrorMsg;
    //[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    //public string ErrorMsg;

    /// <summary>
    /// 互换单标志
    /// </summary>
    public int IsSwapOrder;

    /// <summary>
    /// 资金账号
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;

    /// <summary>
    /// 币种代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;

    /// <summary>
    /// 交易编码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ClientId;

    /// <summary>
    /// 投资单元代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;

    /// <summary>
    /// 保留的无效字段(IP地址)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string Reserve2;    //6.5.1以上

    /// <summary>
    /// Mac地址
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string MacAddress;

    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    ///<summary>
    ///IP地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string IPAddress;
}
