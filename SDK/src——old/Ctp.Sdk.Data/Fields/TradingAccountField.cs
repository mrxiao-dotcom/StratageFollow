using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 资金账户
/// </summary>
public class TradingAccountField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 上次质押金额
    /// </summary>
    public double PreMortgage { get; set; }
    /// <summary>
    /// 上次信用额度
    /// </summary>
    public double PreCredit { get; set; }
    /// <summary>
    /// 上次存款额
    /// </summary>
    public double PreDeposit { get; set; }
    /// <summary>
    /// 上次结算准备金
    /// </summary>
    public double PreBalance { get; set; }
    /// <summary>
    /// 上次占用的保证金
    /// </summary>
    public double PreMargin { get; set; }
    /// <summary>
    /// 利息基数
    /// </summary>
    public double InterestBase { get; set; }
    /// <summary>
    /// 利息收入
    /// </summary>
    public double Interest { get; set; }
    /// <summary>
    /// 入金金额
    /// </summary>
    public double Deposit { get; set; }
    /// <summary>
    /// 出金金额
    /// </summary>
    public double Withdraw { get; set; }
    /// <summary>
    /// 冻结的保证金
    /// </summary>
    public double FrozenMargin { get; set; }
    /// <summary>
    /// 冻结的资金
    /// </summary>
    public double FrozenCash { get; set; }
    /// <summary>
    /// 冻结的手续费
    /// </summary>
    public double FrozenCommission { get; set; }
    /// <summary>
    /// 当前保证金总额
    /// </summary>
    public double CurrMargin { get; set; }
    /// <summary>
    /// 资金差额
    /// </summary>
    public double CashIn { get; set; }
    /// <summary>
    /// 手续费
    /// </summary>
    public double Commission { get; set; }
    /// <summary>
    /// 平仓盈亏
    /// </summary>
    public double CloseProfit { get; set; }
    /// <summary>
    /// 持仓盈亏
    /// </summary>
    public double PositionProfit { get; set; }
    /// <summary>
    /// 期货结算准备金
    /// </summary>
    public double Balance { get; set; }
    /// <summary>
    /// 可用资金
    /// </summary>
    public double Available { get; set; }
    /// <summary>
    /// 可取资金
    /// </summary>
    public double WithdrawQuota { get; set; }
    ///<summary>
    ///基本准备金
    ///</summary>
    public double Reserve { get; set; }
    /// <summary>
    /// 交易日
    /// </summary>
    public string TradingDay { get; set; } = string.Empty;
    /// <summary>
    /// 结算编号
    /// </summary>
    public int SettlementId { get; set; }
    /// <summary>
    /// 信用额度
    /// </summary>
    public double Credit { get; set; }
    /// <summary>
    /// 质押金额
    /// </summary>
    public double Mortgage { get; set; }
    /// <summary>
    /// 交易所保证金
    /// </summary>
    public double ExchangeMargin { get; set; }
    /// <summary>
    /// 投资者交割保证金
    /// </summary>
    public double DeliveryMargin { get; set; }
    /// <summary>
    /// 交易所交割保证金
    /// </summary>
    public double ExchangeDeliveryMargin { get; set; }
    ///<summary>
    ///保底期货结算准备金
    ///</summary>
    public double ReserveBalance { get; set; }
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 上次货币质入金额
    /// </summary>
    public double PreFundMortgageIn { get; set; }
    /// <summary>
    /// 上次货币质出金额
    /// </summary>
    public double PreFundMortgageOut { get; set; }
    /// <summary>
    /// 货币质入金额
    /// </summary>
    public double FundMortgageIn { get; set; }
    /// <summary>
    /// 货币质出金额
    /// </summary>
    public double FundMortgageOut { get; set; }
    /// <summary>
    /// 货币质押余额
    /// </summary>
    public double FundMortgageAvailable { get; set; }
    /// <summary>
    /// 可质押货币金额
    /// </summary>
    public double MortgageableFund { get; set; }
    /// <summary>
    /// 特殊产品占用保证金
    /// </summary>
    public double SpecProductMargin { get; set; }
    /// <summary>
    /// 特殊产品冻结保证金
    /// </summary>
    public double SpecProductFrozenMargin { get; set; }
    /// <summary>
    /// 特殊产品手续费
    /// </summary>
    public double SpecProductCommission { get; set; }
    /// <summary>
    /// 特殊产品冻结手续费
    /// </summary>
    public double SpecProductFrozenCommission { get; set; }
    /// <summary>
    /// 特殊产品持仓盈亏
    /// </summary>
    public double SpecProductPositionProfit { get; set; }
    /// <summary>
    /// 特殊产品平仓盈亏
    /// </summary>
    public double SpecProductCloseProfit { get; set; }
    /// <summary>
    /// 根据持仓盈亏算法计算的特殊产品持仓盈亏
    /// </summary>
    public double SpecProductPositionProfitByAlg { get; set; }
    /// <summary>
    /// 特殊产品交易所保证金
    /// </summary>
    public double SpecProductExchangeMargin { get; set; }
    /// <summary>
    /// 业务类型
    /// </summary>
    public BizTypeType BizType { get; set; }
    /// <summary>
    /// 延时换汇冻结金额
    /// </summary>
    public double FrozenSwap { get; set; }
    /// <summary>
    /// 剩余换汇额度
    /// </summary>
    public double RemainSwap { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public TradingAccountField() { }

    /// <summary>
    /// 构造函数，转换补全数据
    /// </summary>
    /// <param name="tradingAccount">资金账户信息</param>
    public TradingAccountField(CThostFtdcTradingAccountField tradingAccount)
    {
        BrokerId = tradingAccount.BrokerId;
        AccountId = tradingAccount.AccountId;
        PreMortgage = tradingAccount.PreMortgage;
        PreCredit = tradingAccount.PreCredit;
        PreDeposit = tradingAccount.PreDeposit;
        PreBalance = tradingAccount.PreBalance;
        PreMargin = tradingAccount.PreMargin;
        InterestBase = tradingAccount.InterestBase;
        Interest = tradingAccount.Interest;
        Deposit = tradingAccount.Deposit;
        Withdraw = tradingAccount.Withdraw;
        FrozenMargin = tradingAccount.FrozenMargin;
        FrozenCash = tradingAccount.FrozenCash;
        FrozenCommission = tradingAccount.FrozenCommission;
        CurrMargin = tradingAccount.CurrMargin;
        CashIn = tradingAccount.CashIn;
        Commission = tradingAccount.Commission;
        CloseProfit = tradingAccount.CloseProfit;
        PositionProfit = tradingAccount.PositionProfit;
        Balance = tradingAccount.Balance;
        Available = tradingAccount.Available;
        WithdrawQuota = tradingAccount.WithdrawQuota;
        Reserve = tradingAccount.Reserve;
        TradingDay = tradingAccount.TradingDay;
        SettlementId = tradingAccount.SettlementId;
        Credit = tradingAccount.Credit;
        Mortgage = tradingAccount.Mortgage;
        ExchangeMargin = tradingAccount.ExchangeMargin;
        DeliveryMargin = tradingAccount.DeliveryMargin;
        ExchangeDeliveryMargin = tradingAccount.ExchangeDeliveryMargin;
        ReserveBalance = tradingAccount.ReserveBalance;
        CurrencyId = tradingAccount.CurrencyId;
        PreFundMortgageIn = tradingAccount.PreFundMortgageIn;
        PreFundMortgageOut = tradingAccount.PreFundMortgageOut;
        FundMortgageIn = tradingAccount.FundMortgageIn;
        FundMortgageOut = tradingAccount.FundMortgageOut;
        FundMortgageAvailable = tradingAccount.FundMortgageAvailable;
        MortgageableFund = tradingAccount.MortgageableFund;
        SpecProductMargin = tradingAccount.SpecProductMargin;
        SpecProductFrozenMargin = tradingAccount.SpecProductFrozenMargin;
        SpecProductCommission = tradingAccount.SpecProductCommission;
        SpecProductFrozenCommission = tradingAccount.SpecProductFrozenCommission;
        SpecProductPositionProfit = tradingAccount.SpecProductPositionProfit;
        SpecProductCloseProfit = tradingAccount.SpecProductCloseProfit;
        SpecProductPositionProfitByAlg = tradingAccount.SpecProductPositionProfitByAlg;
        SpecProductExchangeMargin = tradingAccount.SpecProductExchangeMargin;
        BizType = tradingAccount.BizType;
        FrozenSwap = tradingAccount.FrozenSwap;
        RemainSwap = tradingAccount.RemainSwap;
    }
}
