using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///期货持仓限制参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcFutureLimitPosiParamField
{
    ///<summary>
    ///投资者范围
    ///</summary>
    public InvestorRangeType InvestorRange;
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
    /// <summary>
    /// 保留的无效字段(产品代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///当日投机开仓数量限制
    ///</summary>
    public int SpecOpenVolume;
    ///<summary>
    ///当日套利开仓数量限制
    ///</summary>
    public int ArbiOpenVolume;
    ///<summary>
    ///当日投机+套利开仓数量限制
    ///</summary>
    public int OpenVolume;
    ///<summary>
    ///产品代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProductId;
}
