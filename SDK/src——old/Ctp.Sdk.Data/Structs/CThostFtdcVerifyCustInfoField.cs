using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///验证客户信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcVerifyCustInfoField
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
    ///长客户姓名
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 161)]
    public string LongCustomerName;
}
