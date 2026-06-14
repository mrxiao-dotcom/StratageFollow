using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///正在同步中的投资者持仓
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcSyncingInvestorPositionField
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
    ///持仓多空方向
    ///</summary>
    public PosiDirectionType PosiDirection;
    ///<summary>
    ///投机套保标志
    ///</summary>
    public HedgeFlagType HedgeFlag;
    ///<summary>
    ///持仓日期
    ///</summary>
    public PositionDateType PositionDate;
    ///<summary>
    ///上日持仓
    ///</summary>
    public int YdPosition;
    ///<summary>
    ///今日持仓
    ///</summary>
    public int Position;
    ///<summary>
    ///多头冻结
    ///</summary>
    public int LongFrozen;
    ///<summary>
    ///空头冻结
    ///</summary>
    public int ShortFrozen;
    ///<summary>
    ///开仓冻结金额
    ///</summary>
    public double LongFrozenAmount;
    ///<summary>
    ///开仓冻结金额
    ///</summary>
    public double ShortFrozenAmount;
    ///<summary>
    ///开仓量
    ///</summary>
    public int OpenVolume;
    ///<summary>
    ///平仓量
    ///</summary>
    public int CloseVolume;
    ///<summary>
    ///开仓金额
    ///</summary>
    public double OpenAmount;
    ///<summary>
    ///平仓金额
    ///</summary>
    public double CloseAmount;
    ///<summary>
    ///持仓成本
    ///</summary>
    public double PositionCost;
    ///<summary>
    ///上次占用的保证金
    ///</summary>
    public double PreMargin;
    ///<summary>
    ///占用的保证金
    ///</summary>
    public double UseMargin;
    ///<summary>
    ///冻结的保证金
    ///</summary>
    public double FrozenMargin;
    ///<summary>
    ///冻结的资金
    ///</summary>
    public double FrozenCash;
    ///<summary>
    ///冻结的手续费
    ///</summary>
    public double FrozenCommission;
    ///<summary>
    ///资金差额
    ///</summary>
    public double CashIn;
    ///<summary>
    ///手续费
    ///</summary>
    public double Commission;
    ///<summary>
    ///平仓盈亏
    ///</summary>
    public double CloseProfit;
    ///<summary>
    ///持仓盈亏
    ///</summary>
    public double PositionProfit;
    ///<summary>
    ///上次结算价
    ///</summary>
    public double PreSettlementPrice;
    ///<summary>
    ///本次结算价
    ///</summary>
    public double SettlementPrice;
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
    ///开仓成本
    ///</summary>
    public double OpenCost;
    ///<summary>
    ///交易所保证金
    ///</summary>
    public double ExchangeMargin;
    ///<summary>
    ///组合成交形成的持仓
    ///</summary>
    public int CombPosition;
    ///<summary>
    ///组合多头冻结
    ///</summary>
    public int CombLongFrozen;
    ///<summary>
    ///组合空头冻结
    ///</summary>
    public int CombShortFrozen;
    ///<summary>
    ///逐日盯市平仓盈亏
    ///</summary>
    public double CloseProfitByDate;
    ///<summary>
    ///逐笔对冲平仓盈亏
    ///</summary>
    public double CloseProfitByTrade;
    ///<summary>
    ///今日持仓
    ///</summary>
    public int TodayPosition;
    ///<summary>
    ///保证金率
    ///</summary>
    public double MarginRateByMoney;
    ///<summary>
    ///保证金率(按手数)
    ///</summary>
    public double MarginRateByVolume;
    ///<summary>
    ///执行冻结
    ///</summary>
    public int StrikeFrozen;
    ///<summary>
    ///执行冻结金额
    ///</summary>
    public double StrikeFrozenAmount;
    ///<summary>
    ///放弃执行冻结
    ///</summary>
    public int AbandonFrozen;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///执行冻结的昨仓
    ///</summary>
    public int YdStrikeFrozen;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
    ///<summary>
    ///大商所持仓成本差值，只有大商所使用
    ///</summary>
    public double PositionCostOffset;
    ///<summary>
    ///tas持仓手数
    ///</summary>
    public int TasPosition;
    ///<summary>
    ///tas持仓成本
    ///</summary>
    public double TasPositionCost;
    ///<summary>
    ///合约代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 81)]
    public string InstrumentId;
}
