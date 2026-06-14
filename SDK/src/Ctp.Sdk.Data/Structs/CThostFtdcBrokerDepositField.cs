using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///经纪公司资金
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerDepositField
{
    ///<summary>
    ///交易日期
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string TradingDay;
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///会员代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string ParticipantId;
    ///<summary>
    ///交易所代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 9)]
    public string ExchangeId;
    ///<summary>
    ///上次结算准备金
    ///</summary>
    public double PreBalance;
    ///<summary>
    ///当前保证金总额
    ///</summary>
    public double CurrMargin;
    ///<summary>
    ///平仓盈亏
    ///</summary>
    public double CloseProfit;
    ///<summary>
    ///期货结算准备金
    ///</summary>
    public double Balance;
    ///<summary>
    ///入金金额
    ///</summary>
    public double Deposit;
    ///<summary>
    ///出金金额
    ///</summary>
    public double Withdraw;
    ///<summary>
    ///可提资金
    ///</summary>
    public double Available;
    ///<summary>
    ///基本准备金
    ///</summary>
    public double Reserve;
    ///<summary>
    ///冻结的保证金
    ///</summary>
    public double FrozenMargin;
}
