using Ctp.Sdk.Data.Enums;
using System.Runtime.InteropServices;

namespace Ctp.Sdk.Data.Structs;

/// <summary>
///资金账户
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct CThostFtdcTradingAccountField
{
    ///<summary>
    ///经纪公司代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 11)]
    public string BrokerId;
    ///<summary>
    ///投资者帐号
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 13)]
    public string AccountId;
    ///<summary>
    ///上次质押金额
    ///</summary>
    public double PreMortgage;
    ///<summary>
    ///上次信用额度
    ///</summary>
    public double PreCredit;
    ///<summary>
    ///上次存款额
    ///</summary>
    public double PreDeposit;
    ///<summary>
    ///上次结算准备金
    ///</summary>
    public double PreBalance;
    ///<summary>
    ///上次占用的保证金
    ///</summary>
    public double PreMargin;
    ///<summary>
    ///利息基数
    ///</summary>
    public double InterestBase;
    ///<summary>
    ///利息收入
    ///</summary>
    public double Interest;
    ///<summary>
    ///入金金额
    ///</summary>
    public double Deposit;
    ///<summary>
    ///出金金额
    ///</summary>
    public double Withdraw;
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
    ///当前保证金总额
    ///</summary>
    public double CurrMargin;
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
    ///期货结算准备金
    ///</summary>
    public double Balance;
    ///<summary>
    ///可用资金
    ///</summary>
    public double Available;
    ///<summary>
    ///可取资金
    ///</summary>
    public double WithdrawQuota;
    ///<summary>
    ///基本准备金
    ///</summary>
    public double Reserve;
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
    ///信用额度
    ///</summary>
    public double Credit;
    ///<summary>
    ///质押金额
    ///</summary>
    public double Mortgage;
    ///<summary>
    ///交易所保证金
    ///</summary>
    public double ExchangeMargin;
    ///<summary>
    ///投资者交割保证金
    ///</summary>
    public double DeliveryMargin;
    ///<summary>
    ///交易所交割保证金
    ///</summary>
    public double ExchangeDeliveryMargin;
    ///<summary>
    ///保底期货结算准备金
    ///</summary>
    public double ReserveBalance;
    ///<summary>
    ///币种代码
    ///</summary>
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 4)]
    public string CurrencyId;
    ///<summary>
    ///上次货币质入金额
    ///</summary>
    public double PreFundMortgageIn;
    ///<summary>
    ///上次货币质出金额
    ///</summary>
    public double PreFundMortgageOut;
    ///<summary>
    ///货币质入金额
    ///</summary>
    public double FundMortgageIn;
    ///<summary>
    ///货币质出金额
    ///</summary>
    public double FundMortgageOut;
    ///<summary>
    ///货币质押余额
    ///</summary>
    public double FundMortgageAvailable;
    ///<summary>
    ///可质押货币金额
    ///</summary>
    public double MortgageableFund;
    ///<summary>
    ///特殊产品占用保证金
    ///</summary>
    public double SpecProductMargin;
    ///<summary>
    ///特殊产品冻结保证金
    ///</summary>
    public double SpecProductFrozenMargin;
    ///<summary>
    ///特殊产品手续费
    ///</summary>
    public double SpecProductCommission;
    ///<summary>
    ///特殊产品冻结手续费
    ///</summary>
    public double SpecProductFrozenCommission;
    ///<summary>
    ///特殊产品持仓盈亏
    ///</summary>
    public double SpecProductPositionProfit;
    ///<summary>
    ///特殊产品平仓盈亏
    ///</summary>
    public double SpecProductCloseProfit;
    ///<summary>
    ///根据持仓盈亏算法计算的特殊产品持仓盈亏
    ///</summary>
    public double SpecProductPositionProfitByAlg;
    ///<summary>
    ///特殊产品交易所保证金
    ///</summary>
    public double SpecProductExchangeMargin;
    ///<summary>
    ///业务类型
    ///</summary>
    public BizTypeType BizType;
    ///<summary>
    ///延时换汇冻结金额
    ///</summary>
    public double FrozenSwap;
    ///<summary>
    ///剩余换汇额度
    ///</summary>
    public double RemainSwap;
}
