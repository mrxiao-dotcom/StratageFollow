using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///客户通知
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcNoticeField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///消息正文
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 501)]
    public string Content;
    ///<summary>
    ///经纪公司通知内容序列号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2)]
    public string SequenceLabel;
}
