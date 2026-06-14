using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///查询交易所公告
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQryBulletinField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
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
}
