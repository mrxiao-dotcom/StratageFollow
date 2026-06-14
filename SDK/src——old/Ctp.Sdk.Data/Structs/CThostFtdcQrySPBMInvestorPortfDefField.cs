using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 投资者套餐选择查询
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcQrySPBMInvestorPortfDefField
{
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    /// <summary>
    /// 投资者代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
}
