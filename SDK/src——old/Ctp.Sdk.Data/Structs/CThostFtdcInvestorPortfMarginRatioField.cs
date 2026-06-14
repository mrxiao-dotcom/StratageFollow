using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// 投资者新型组合保证金系数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorPortfMarginRatioField
{
    /// <summary>
    /// 投资者范围
    /// </summary>
	public InvestorRangeType InvestorRange;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    /// <summary>
    /// 投资者代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 会员对投资者收取的保证金和交易所对投资者收取的保证金的比例
    /// </summary>
    public double MarginRatio;
}
