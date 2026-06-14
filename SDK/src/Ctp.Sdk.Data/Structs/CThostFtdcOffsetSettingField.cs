using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 对冲设置
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcOffsetSettingField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    /// <summary>
    /// 投资者代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    /// <summary>
    /// 合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    /// <summary>
    /// 标的期货合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string UnderlyingInstrId;
    /// <summary>
    /// 产品代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ProductId;
    /// <summary>
    /// 对冲类型
    /// </summary>
    public OffsetTypeType OffsetType;
    /// <summary>
    /// 申请对冲的合约数量
    /// </summary>
    public int Volume;
    /// <summary>
    /// 是否对冲
    /// </summary>
    public int IsOffset;
    /// <summary>
    /// 请求编号
    /// </summary>
    public int RequestId;
    /// <summary>
    /// 用户代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// IP地址
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string IPAddress;
    /// <summary>
    /// Mac地址
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string MacAddress;
    /// <summary>
    /// 交易所合约代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ExchangeInstId;
    /// <summary>
    /// 交易所期权系列号
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ExchangeSerialNo;
    /// <summary>
    /// 交易所产品代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ExchangeProductId;
    /// <summary>
    /// 会员代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ParticipantId;
    /// <summary>
    /// 客户代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ClientId;
    /// <summary>
    /// 交易所交易员代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string TraderId;
    /// <summary>
    /// 安装编号
    /// </summary>
    public int InstallId;
    /// <summary>
    /// 对冲提交状态
    /// </summary>
    public OrderSubmitStatusType OrderSubmitStatus;
    /// <summary>
    /// 交易日
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId;
    /// <summary>
    /// 报单日期
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string InsertDate;
    /// <summary>
    /// 插入时间
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string InsertTime;
    /// <summary>
    /// 撤销时间
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CancelTime;
    /// <summary>
    /// 对冲设置结果
    /// </summary>
    public ExecResultType ExecResult;
    /// <summary>
    /// 序号
    /// </summary>
    public int SequenceNo;
    /// <summary>
    /// 前置编号
    /// </summary>
    public int FrontId;
    /// <summary>
    /// 会话编号
    /// </summary>
    public int SessionId;
    /// <summary>
    /// 状态信息
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string StatusMsg;
    /// <summary>
    /// 操作用户代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string ActiveUserId;
    /// <summary>
    /// 经纪公司报单编号
    /// </summary>
    public int BrokerOffsetSettingSeq;
}
