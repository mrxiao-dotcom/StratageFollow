using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///交易编码
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTradingCodeField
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
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///客户代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ClientId;
    ///<summary>
    ///是否活跃
    ///</summary>
    public int IsActive;
    ///<summary>
    ///交易编码类型
    ///</summary>
    public ClientIdTypeType ClientIdType;
    ///<summary>
    ///营业部编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string BranchId;
    ///<summary>
    ///业务类型
    ///</summary>
    public BizTypeType BizType;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
}
