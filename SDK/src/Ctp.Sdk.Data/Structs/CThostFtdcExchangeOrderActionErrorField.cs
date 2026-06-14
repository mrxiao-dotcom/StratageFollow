using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易所报单操作失败
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcExchangeOrderActionErrorField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///报单编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string OrderSysId;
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
    ///本地报单编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string OrderLocalId;
    ///<summary>
    ///操作本地编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string ActionLocalId;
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
}
