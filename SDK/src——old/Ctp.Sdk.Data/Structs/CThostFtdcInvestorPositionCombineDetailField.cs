using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///投资者组合持仓明细
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorPositionCombineDetailField
{
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///开仓日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string OpenDate;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///结算编号
    ///</summary>
    public int SettlementId;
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
    ///组合编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string ComTradeId;
    ///<summary>
    ///撮合编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string TradeId;
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
    ///<summary>
    ///投机套保标志
    ///</summary>
    public HedgeFlagType HedgeFlag;
    ///<summary>
    ///买卖
    ///</summary>
    public DirectionType Direction;
    ///<summary>
    ///持仓量
    ///</summary>
    public int TotalAmt;
    ///<summary>
    ///投资者保证金
    ///</summary>
    public double Margin;
    ///<summary>
    ///交易所保证金
    ///</summary>
    public double ExchMargin;
    ///<summary>
    ///保证金率
    ///</summary>
    public double MarginRateByMoney;
    ///<summary>
    ///保证金率(按手数)
    ///</summary>
    public double MarginRateByVolume;
    ///<summary>
    ///单腿编号
    ///</summary>
    public int LegId;
    ///<summary>
    ///单腿乘数
    ///</summary>
    public int LegMultiple;
    /// <summary>
    /// 保留的无效字段(组合持仓合约编码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve2;    //6.5.1以上
    ///<summary>
    ///成交组号
    ///</summary>
    public int TradeGroupId;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
    ///<summary>
    ///组合持仓合约编码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string CombInstrumentId;
}
