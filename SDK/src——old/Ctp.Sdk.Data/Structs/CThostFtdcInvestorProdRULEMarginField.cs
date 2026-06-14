using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
/// 投资者产品RULE保证金
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorProdRULEMarginField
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
    /// 合约类型
    /// </summary>
    public InstrumentClassType InstrumentClass;
    /// <summary>
    /// 商品群号
    /// </summary>
    public int CommodityGroupId;
    /// <summary>
    /// 买标准持仓
    /// </summary>
    public double BStdPosition;
    /// <summary>
    /// 卖标准持仓
    /// </summary>
    public double SStdPosition;
    /// <summary>
    /// 买标准开仓冻结
    /// </summary>
    public double BStdOpenFrozen;
    /// <summary>
    /// 卖标准开仓冻结
    /// </summary>
    public double SStdOpenFrozen;
    /// <summary>
    /// 买标准平仓冻结
    /// </summary>
    public double BStdCloseFrozen;
    /// <summary>
    /// 卖标准平仓冻结
    /// </summary>
    public double SStdCloseFrozen;
    /// <summary>
    /// 品种内对冲标准持仓
    /// </summary>
    public double IntraProdStdPosition;
    /// <summary>
    /// 品种内单腿标准持仓
    /// </summary>
    public double NetStdPosition;
    /// <summary>
    /// 品种间对冲标准持仓
    /// </summary>
    public double InterProdStdPosition;
    /// <summary>
    /// 单腿标准持仓
    /// </summary>
    public double SingleStdPosition;
    /// <summary>
    /// 品种内对锁保证金
    /// </summary>
    public double IntraProdMargin;
    /// <summary>
    /// 品种间对锁保证金
    /// </summary>
    public double InterProdMargin;
    /// <summary>
    /// 跨品种单腿保证金
    /// </summary>
    public double SingleMargin;
    /// <summary>
    /// 非组合合约保证金
    /// </summary>
    public double NonCombMargin;
    /// <summary>
    /// 附加保证金
    /// </summary>
    public double AddOnMargin;
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchMargin;
    /// <summary>
    /// 附加冻结保证金
    /// </summary>
    public double AddOnFrozenMargin;
    /// <summary>
    /// 开仓冻结保证金
    /// </summary>
    public double OpenFrozenMargin;
    /// <summary>
    /// 平仓冻结保证金
    /// </summary>
    public double CloseFrozenMargin;
    /// <summary>
    /// 品种保证金
    /// </summary>
    public double Margin;
    /// <summary>
    /// 冻结保证金
    /// </summary>
    public double FrozenMargin;
}
