using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///银期转帐报文头
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTransferHeaderField
{
    ///<summary>
    ///版本号，常量，1.0
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string Version;
    ///<summary>
    ///交易代码，必填
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string TradeCode;
    ///<summary>
    ///交易日期，必填，格式：yyyymmdd
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeDate;
    ///<summary>
    ///交易时间，必填，格式：hhmmss
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeTime;
    ///<summary>
    ///发起方流水号，N/A
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradeSerial;
    ///<summary>
    ///期货公司代码，必填
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string FutureId;
    ///<summary>
    ///银行代码，根据查询银行得到，必填
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string BankId;
    ///<summary>
    ///银行分中心代码，根据查询银行得到，必填
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 5)]
    public string BankBrchId;
    ///<summary>
    ///操作员，N/A
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string OperNo;
    ///<summary>
    ///交易设备类型，N/A
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 3)]
    public string DeviceId;
    ///<summary>
    ///记录数，N/A
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string RecordNum;
    ///<summary>
    ///会话编号，N/A
    ///</summary>
    public int SessionId;
    ///<summary>
    ///请求编号，N/A
    ///</summary>
    public int RequestId;
}
