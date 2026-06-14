using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///验证期货资金密码和客户信息
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcDepositResultInformField
{
    ///<summary>
    ///出入金流水号，该流水号为银期报盘返回的流水号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 15)]
    public string DepositSeqNo;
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
    ///入金金额
    ///</summary>
    public double Deposit;
    ///<summary>
    ///请求编号
    ///</summary>
    public int RequestId;
    ///<summary>
    ///返回代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 7)]
    public string ReturnCode;
    ///<summary>
    ///返回码描述
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 129)]
    public string DescrInfoForReturnCode;
}
