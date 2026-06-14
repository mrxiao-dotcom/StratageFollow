using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///银行账户属性
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcAccountPropertyField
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
    ///银行统一标识类型
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string BankId;
    ///<summary>
    ///银行账户
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string BankAccount;
    ///<summary>
    ///银行账户的开户人名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 101)]
    public string OpenName;
    ///<summary>
    ///银行账户的开户行
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 101)]
    public string OpenBank;
    ///<summary>
    ///是否活跃
    ///</summary>
    public int IsActive;
    ///<summary>
    ///账户来源
    ///0:银期同步
    ///1:手工录入
    ///</summary>
    public AccountSourceTypeType AccountSourceType;
    ///<summary>
    ///开户日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string OpenDate;
    ///<summary>
    ///注销日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string CancelDate;
    ///<summary>
    ///录入员代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 65)]
    public string OperatorId;
    ///<summary>
    ///录入日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string OperateDate;
    ///<summary>
    ///录入时间
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string OperateTime;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
}
