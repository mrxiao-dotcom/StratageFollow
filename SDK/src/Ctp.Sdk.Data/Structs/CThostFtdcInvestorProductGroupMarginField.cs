using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///投资者品种/跨品种保证金
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcInvestorProductGroupMarginField
{
    ///<summary>
    ///品种/跨品种标示
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 31)]
    public string ProductGroupId;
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
    ///交易日
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///结算编号
    ///</summary>
    public int SettlementId;
    ///<summary>
    ///冻结的保证金
    ///</summary>
    public double FrozenMargin;
    ///<summary>
    ///多头冻结的保证金
    ///</summary>
    public double LongFrozenMargin;
    ///<summary>
    ///空头冻结的保证金
    ///</summary>
    public double ShortFrozenMargin;
    ///<summary>
    ///占用的保证金
    ///</summary>
    public double UseMargin;
    ///<summary>
    ///多头保证金
    ///</summary>
    public double LongUseMargin;
    ///<summary>
    ///空头保证金
    ///</summary>
    public double ShortUseMargin;
    ///<summary>
    ///交易所保证金
    ///</summary>
    public double ExchMargin;
    ///<summary>
    ///交易所多头保证金
    ///</summary>
    public double LongExchMargin;
    ///<summary>
    ///交易所空头保证金
    ///</summary>
    public double ShortExchMargin;
    ///<summary>
    ///平仓盈亏
    ///</summary>
    public double CloseProfit;
    ///<summary>
    ///冻结的手续费
    ///</summary>
    public double FrozenCommission;
    ///<summary>
    ///手续费
    ///</summary>
    public double Commission;
    ///<summary>
    ///冻结的资金
    ///</summary>
    public double FrozenCash;
    ///<summary>
    ///资金差额
    ///</summary>
    public double CashIn;
    ///<summary>
    ///持仓盈亏
    ///</summary>
    public double PositionProfit;
    ///<summary>
    ///折抵总金额
    ///</summary>
    public double OffsetAmount;
    ///<summary>
    ///多头折抵总金额
    ///</summary>
    public double LongOffsetAmount;
    ///<summary>
    ///空头折抵总金额
    ///</summary>
    public double ShortOffsetAmount;
    ///<summary>
    ///交易所折抵总金额
    ///</summary>
    public double ExchOffsetAmount;
    ///<summary>
    ///交易所多头折抵总金额
    ///</summary>
    public double LongExchOffsetAmount;
    ///<summary>
    ///交易所空头折抵总金额
    ///</summary>
    public double ShortExchOffsetAmount;
    ///<summary>
    ///投机套保标志
    ///</summary>
    public HedgeFlagType HedgeFlag;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///投资单元代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 17)]
    public string InvestUnitId;
}
