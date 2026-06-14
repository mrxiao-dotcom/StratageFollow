using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///经纪公司可提资金算法表
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerWithdrawAlgorithmField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///可提资金算法
    ///</summary>
    public AlgorithmType WithdrawAlgorithm;
    ///<summary>
    ///资金使用率
    ///</summary>
    public double UsingRatio;
    ///<summary>
    ///可提是否包含平仓盈利
    ///</summary>
    public IncludeCloseProfitType IncludeCloseProfit;
    ///<summary>
    ///本日无仓且无成交客户是否受可提比例限制
    ///</summary>
    public AllWithoutTradeType AllWithoutTrade;
    ///<summary>
    ///可用是否包含平仓盈利
    ///</summary>
    public IncludeCloseProfitType AvailIncludeCloseProfit;
    ///<summary>
    ///是否启用用户事件
    ///</summary>
    public int IsBrokerUserEvent;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///货币质押比率
    ///</summary>
    public double FundMortgageRatio;
    ///<summary>
    ///权益算法
    ///</summary>
    public BalanceAlgorithmType BalanceAlgorithm;
}
