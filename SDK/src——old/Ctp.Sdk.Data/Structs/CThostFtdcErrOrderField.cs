using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///错误报单
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcErrOrderField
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
    ///用户强评标志
    ///</summary>
    public int UserForceClose;
    ///<summary>
    ///错误代码
    ///</summary>
    public int ErrorId;
    ///<summary>
    ///错误信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 81)]
    public byte[] ErrorMsg;
    //[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    //public string ErrorMsg;
    ///<summary>
    ///互换单标志
    ///</summary>
    public int IsSwapOrder;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    ///<summary>
    ///资金账号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///交易编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ClientId;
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
