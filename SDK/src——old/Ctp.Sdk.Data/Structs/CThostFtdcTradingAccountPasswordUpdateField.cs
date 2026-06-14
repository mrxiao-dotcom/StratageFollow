using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

///<summary>
///资金账户口令变更域
///</summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTradingAccountPasswordUpdateField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;
    ///<summary>
    ///原来的口令
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string OldPassword;
    ///<summary>
    ///新的口令
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string NewPassword;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
}
