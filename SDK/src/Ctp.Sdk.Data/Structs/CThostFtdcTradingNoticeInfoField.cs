using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///用户事件通知信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTradingNoticeInfoField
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
    ///<summary>
    ///发送时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string SendTime;
    ///<summary>
    ///消息正文
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 501)]
    public string FieldContent;
    ///<summary>
    ///序列系列号
    ///</summary>
    public short SequenceSeries;
    ///<summary>
    ///序列号
    ///</summary>
    public int SequenceNo;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
}
