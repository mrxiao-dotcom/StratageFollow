using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///联系人
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcLinkManField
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
    ///联系人类型
    ///</summary>
    public PersonTypeType PersonType;
    ///<summary>
    ///证件类型
    ///</summary>
    public IdCardTypeType IdentifiedCardType;
    ///<summary>
    ///证件号码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 51)]
    public string IdentifiedCardNo;
    ///<summary>
    ///名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string PersonName;
    ///<summary>
    ///联系电话
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Telephone;
    ///<summary>
    ///通讯地址
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 101)]
    public string Address;
    ///<summary>
    ///邮政编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string ZipCode;
    ///<summary>
    ///优先级
    ///</summary>
    public int Priority;
    ///<summary>
    ///开户邮政编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string UOAZipCode;
    ///<summary>
    ///全称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 101)]
    public string PersonFullName;
}
