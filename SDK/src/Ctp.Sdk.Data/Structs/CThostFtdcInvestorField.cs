using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///投资者
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorField
{
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者分组代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorGroupId;
    ///<summary>
    ///投资者名称
    ///</summary>
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = 81)]
    public byte[] InvestorName;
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
    ///是否活跃
    ///</summary>
    public int IsActive;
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
    ///开户日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string OpenDate;
    ///<summary>
    ///手机
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string Mobile;
    ///<summary>
    ///手续费率模板代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string CommModelId;
    ///<summary>
    ///保证金率模板代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string MarginModelId;
    /// <summary>
    /// 是否频率控制
    /// </summary>
    public EnumBoolType IsOrderFreq;
    /// <summary>
    /// 是否开仓限制
    /// </summary>
    public EnumBoolType IsOpenVolLimit;
}
