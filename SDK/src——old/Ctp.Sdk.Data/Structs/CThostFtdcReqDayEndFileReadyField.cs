using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///日终文件就绪请求
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcReqDayEndFileReadyField
{
    ///<summary>
    ///业务功能码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string TradeCode;
    ///<summary>
    ///银行代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string BankId;
    ///<summary>
    ///银行分支机构代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string BankBranchId;
    ///<summary>
    ///期商代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///期商分支机构代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string BrokerBranchId;
    ///<summary>
    ///交易日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeDate;
    ///<summary>
    ///交易时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeTime;
    ///<summary>
    ///银行流水号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string BankSerial;
    ///<summary>
    ///交易系统日期 
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///银期平台消息流水号
    ///</summary>
    public int PlateSerial;
    ///<summary>
    ///最后分片标志
    ///</summary>
    public LastFragmentType LastFragment;
    ///<summary>
    ///会话号
    ///</summary>
    public int SessionId;
    ///<summary>
    ///文件业务功能
    ///</summary>
    public FileBusinessCodeType FileBusinessCode;
    ///<summary>
    ///摘要
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 36)]
    public string Digest;
}
