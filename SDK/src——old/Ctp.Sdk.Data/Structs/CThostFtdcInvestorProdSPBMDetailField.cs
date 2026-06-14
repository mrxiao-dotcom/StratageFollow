using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;
/// <summary>
/// 投资者产品SPBM明细
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorProdSPBMDetailField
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
    /// 品种代码
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string ProdFamilyCode;
    /// <summary>
    /// 合约内对锁保证金
    /// </summary>
	public double IntraInstrMargin;
    /// <summary>
    /// 买归集保证金
    /// </summary>
    public double BCollectingMargin;
    /// <summary>
    /// 卖归集保证金
    /// </summary>
    public double SCollectingMargin;
    /// <summary>
    /// 品种内合约间对锁保证金
    /// </summary>
    public double IntraProdMargin;
    /// <summary>
    /// 净保证金
    /// </summary>
    public double NetMargin;
    /// <summary>
    /// 产品间对锁保证金
    /// </summary>
    public double InterProdMargin;
    /// <summary>
    /// 裸保证金
    /// </summary>
    public double SingleMargin;
    /// <summary>
    /// 附加保证金
    /// </summary>
    public double AddOnMargin;
    /// <summary>
    /// 交割月保证金
    /// </summary>
    public double DeliveryMargin;
    /// <summary>
    /// 看涨期权最低风险
    /// </summary>
    public double CallOptionMinRisk;
    /// <summary>
    /// 看跌期权最低风险
    /// </summary>
    public double PutOptionMinRisk;
    /// <summary>
    /// 卖方期权最低风险
    /// </summary>
    public double OptionMinRisk;
    /// <summary>
    /// 买方期权冲抵价值
    /// </summary>
    public double OptionValueOffset;
    /// <summary>
    /// 卖方期权权利金
    /// </summary>
    public double OptionRoyalty;
    /// <summary>
    /// 价值冲抵
    /// </summary>
    public double RealOptionValueOffset;
    /// <summary>
    /// 保证金
    /// </summary>
    public double Margin;
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin;
}
