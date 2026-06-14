using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///验证期货资金密码和客户信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcVerifyFuturePasswordAndCustInfoField
{
    ///<summary>
    ///客户姓名
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 51)]
    public string CustomerName;
    ///<summary>
    ///证件类型
    ///</summary>
    public IdCardTypeType IdCardType;
    ///<summary>
    ///证件号码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 51)]
    public string IdentifiedCardNo;
    ///<summary>
    ///客户类型
    ///</summary>
    public CustTypeType CustType;
    ///<summary>
    ///投资者帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;
    ///<summary>
    ///期货密码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Password;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///长客户姓名
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 161)]
    public string LongCustomerName;
}
