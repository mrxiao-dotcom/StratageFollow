using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易所公告
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBulletinField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///公告编号
    ///</summary>
    public int BulletinId;
    ///<summary>
    ///序列号
    ///</summary>
    public int SequenceNo;
    ///<summary>
    ///公告类型
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 3)]
    public string NewsType;
    ///<summary>
    ///紧急程度
    ///</summary>
    public char NewsUrgency;
    ///<summary>
    ///发送时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string SendTime;
    ///<summary>
    ///消息摘要
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string Abstract;
    ///<summary>
    ///消息来源
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string ComeFrom;
    ///<summary>
    ///消息正文
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 501)]
    public string Content;
    ///<summary>
    ///WEB地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 201)]
    public string URLLink;
    ///<summary>
    ///市场代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string MarketId;
}
