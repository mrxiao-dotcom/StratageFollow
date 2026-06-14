using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询经纪公司用户事件
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerUserEventField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///用户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///用户事件类型
    ///</summary>
    public UserEventTypeType UserEventType;
    ///<summary>
    ///用户事件序号
    ///</summary>
    public int EventSequenceNo;
    ///<summary>
    ///事件发生日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string EventDate;
    ///<summary>
    ///事件发生时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string EventTime;
    ///<summary>
    ///用户事件信息
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 1025)]
    public string UserEventInfo;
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
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
