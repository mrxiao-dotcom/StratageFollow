using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///经纪公司交易参数
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcBrokerTradingParamsField
{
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
    ///保证金价格类型
    ///1:昨结算价
    ///2:最新价
    ///3:成交均价
    ///4:开仓价
    ///</summary>
    public MarginPriceTypeType MarginPriceType;
    ///<summary>
    ///盈亏算法
    ///1:浮盈浮亏都计算
    ///2:浮盈不计，浮亏计
    ///3:浮盈计，浮亏不计
    ///4:浮盈浮亏都不计算
    ///</summary>
    public AlgorithmType Algorithm;
    ///<summary>
    ///可用是否包含平仓盈利
    ///0:包含平仓盈利
    ///2:不包含平仓盈利
    ///</summary>
    public IncludeCloseProfitType AvailIncludeCloseProfit;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///期权权利金价格类型
    ///</summary>
    public OptionRoyaltyPriceTypeType OptionRoyaltyPriceType;
    ///<summary>
    ///投资者帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;
}
