using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易所执行宣告信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcExchangeExecOrderField
{
    ///<summary>
    ///数量
    ///</summary>
    public int Volume;
    ///<summary>
    ///请求编号
    ///</summary>
    public int RequestId;
    ///<summary>
    ///业务单元
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string BusinessUnit;
    ///<summary>
    ///开平标志
    ///</summary>
    public OffsetFlagType OffsetFlag;
    ///<summary>
    ///投机套保标志
    ///</summary>
    public HedgeFlagType HedgeFlag;
    ///<summary>
    ///执行类型
    ///</summary>
    public ActionTypeType ActionType;
    ///<summary>
    ///保留头寸申请的持仓方向
    ///</summary>
    public PosiDirectionType PosiDirection;
    ///<summary>
    ///期权行权后是否保留期货头寸的标记,该字段已废弃
    ///</summary>
    public ExecOrderPositionFlagType ReservePositionFlag;
    ///<summary>
    ///期权行权后生成的头寸是否自动平仓
    ///</summary>
    public ExecOrderCloseFlagType CloseFlag;
    ///<summary>
    ///本地执行宣告编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string ExecOrderLocalId;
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
    ///执行宣告提交状态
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
    ///执行宣告编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string ExecOrderSysId;
    ///<summary>
    ///报单日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string InsertDate;
    ///<summary>
    ///插入时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string InsertTime;
    ///<summary>
    ///撤销时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CancelTime;
    ///<summary>
    ///执行结果
    ///</summary>
    public ExecResultType ExecResult;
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
