using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///经纪公司可提资金算法表
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorWithdrawAlgorithmField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者范围
    ///</summary>
    public InvestorRangeType InvestorRange;
    ///<summary>
    ///投资者代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    ///<summary>
    ///可提资金比例
    ///</summary>
    public double UsingRatio;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///货币质押比率
    ///</summary>
    public double FundMortgageRatio;
}
