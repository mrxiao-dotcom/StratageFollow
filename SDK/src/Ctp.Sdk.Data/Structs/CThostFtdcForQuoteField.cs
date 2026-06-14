using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///询价
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcForQuoteField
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
    ///询价引用
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string ForQuoteRef;
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///本地询价编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string ForQuoteLocalId;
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
    public string Reserve2;    //6.5.1以上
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
    ///询价状态
    ///</summary>
    public ForQuoteStatusType ForQuoteStatus;
    ///<summary>
    ///前置编号
    ///</summary>
    public int FrontId;
    ///<summary>
    ///会话编号
    ///</summary>
    public int SessionId;
    ///<summary>
    ///状态信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 81)]
    public byte[] StatusMsg;
    //[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    //public string StatusMsg;
    ///<summary>
    ///操作用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string ActiveUserId;
    ///<summary>
    ///经纪公司询价编号
    ///</summary>
    public int BrokerForQutoSeq;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    /// <summary>
    /// 保留的无效字段(IP地址)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string Reserve3;    //6.5.1以上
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
