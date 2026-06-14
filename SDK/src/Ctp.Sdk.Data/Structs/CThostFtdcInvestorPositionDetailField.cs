using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///投资者持仓明细
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorPositionDetailField
{
    /// <summary>
    /// 保留的无效字段(合约代码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve1;    //6.5.1以上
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
    ///投机套保标志
    ///</summary>
    public HedgeFlagType HedgeFlag;
    ///<summary>
    ///买卖
    ///</summary>
    public DirectionType Direction;
    ///<summary>
    ///开仓日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string OpenDate;
    ///<summary>
    ///成交编号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 21)]
    public string TradeId;
    ///<summary>
    ///数量
    ///</summary>
    public int Volume;
    ///<summary>
    ///开仓价
    ///</summary>
    public double OpenPrice;
    ///<summary>
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///结算编号
    ///</summary>
    public int SettlementId;
    ///<summary>
    ///成交类型
    ///</summary>
    public TradeTypeType TradeType;
    /// <summary>
    /// 保留的无效字段(组合持仓合约编码)
    /// </summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string Reserve2;    //6.5.1以上
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///逐日盯市平仓盈亏
    ///</summary>
    public double CloseProfitByDate;
    ///<summary>
    ///逐笔对冲平仓盈亏
    ///</summary>
    public double CloseProfitByTrade;
    ///<summary>
    ///逐日盯市持仓盈亏
    ///</summary>
    public double PositionProfitByDate;
    ///<summary>
    ///逐笔对冲持仓盈亏
    ///</summary>
    public double PositionProfitByTrade;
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
    ///昨结算价
    ///</summary>
    public double LastSettlementPrice;
    ///<summary>
    ///结算价
    ///</summary>
    public double SettlementPrice;
    ///<summary>
    ///平仓量
    ///</summary>
    public int CloseVolume;
    ///<summary>
    ///平仓金额
    ///</summary>
    public double CloseAmount;
    ///<summary>
    ///先开先平剩余数量（DCE）
    ///</summary>
    public int TimeFirstVolume;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    ///<summary>
    ///特殊持仓标志
    ///</summary>
    public SpecPosiTypeType SpecPosiType;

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
