using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///期商签到通知
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcNotifyFutureSignInField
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
    ///安装编号
    ///</summary>
    public int InstallId;
    ///<summary>
    ///用户标识
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 16)]
    public string UserId;
    ///<summary>
    ///摘要
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 36)]
    public string Digest;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///渠道标志
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 3)]
    public string DeviceId;
    ///<summary>
    ///期货公司银行编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 33)]
    public string BrokerIdByBank;
    ///<summary>
    ///交易柜员
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string OperNo;
    ///<summary>
    ///请求编号
    ///</summary>
    public int RequestId;
    ///<summary>
    ///交易Id
    ///</summary>
    public int TId;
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
    ///<summary>
    ///PIN密钥
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
    public string PinKey;
    ///<summary>
    ///MAC密钥
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
    public string MacKey;
}
