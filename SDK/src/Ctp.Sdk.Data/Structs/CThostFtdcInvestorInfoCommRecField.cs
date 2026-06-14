using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 投资者申报费阶梯收取记录
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorInfoCommRecField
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
    /// 投资者代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string InvestorId;
    /// <summary>
    /// 商品代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    /// <summary>
    /// 报单总笔数
    /// </summary>
    public int OrderCount;
    /// <summary>
    /// 撤单总笔数
    /// </summary>
    public int OrderActionCount;
    /// <summary>
    /// 询价总次数
    /// </summary>
    public int ForQuoteCnt;
    /// <summary>
    /// 申报费
    /// </summary>
    public double InfoComm;
    /// <summary>
    /// 是否期权系列
    /// </summary>
    public int IsOptSeries;
    /// <summary>
    /// 品种代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 41)]
    public string ProductId;
    /// <summary>
    /// 信息量总量
    /// </summary>
    public int InfoCnt;
}
