using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 投资者新组保设置
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorPortfSettingField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    /// <summary>
    /// 投资者编号
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    /// <summary>
    /// 投机套保标志
    /// </summary>
	public HedgeFlagType HedgeFlag;
    /// <summary>
    /// 是否开启新组保
    /// </summary>
    public int UsePortf;
}
