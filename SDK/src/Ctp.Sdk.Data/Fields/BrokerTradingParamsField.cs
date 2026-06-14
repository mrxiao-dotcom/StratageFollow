using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 经纪公司交易参数
/// </summary>
public class BrokerTradingParamsField
{
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 保证金价格类型
    /// 1:昨结算价
    /// 2:最新价
    /// 3:成交均价
    /// 4:开仓价
    /// </summary>
    public MarginPriceTypeType MarginPriceType { get; set; }
    /// <summary>
    /// 盈亏算法
    /// 1:浮盈浮亏都计算
    /// 2:浮盈不计，浮亏计
    /// 3:浮盈计，浮亏不计
    /// 4:浮盈浮亏都不计算
    /// </summary>
    public AlgorithmType Algorithm { get; set; }
    /// <summary>
    /// 可用是否包含平仓盈利
    /// 0:包含平仓盈利
    /// 2:不包含平仓盈利
    /// </summary>
    public IncludeCloseProfitType AvailIncludeCloseProfit { get; set; }
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;
    /// <summary>
    /// 期权权利金价格类型
    /// </summary>
    public OptionRoyaltyPriceTypeType OptionRoyaltyPriceType { get; set; }
    /// <summary>
    /// 投资者帐号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public BrokerTradingParamsField()
    {
    }

    /// <summary>
    /// 从结构体创建实例
    /// </summary>
    /// <param name="field">结构体</param>
    public BrokerTradingParamsField(CThostFtdcBrokerTradingParamsField field)
    {
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        MarginPriceType = field.MarginPriceType;
        Algorithm = field.Algorithm;
        AvailIncludeCloseProfit = field.AvailIncludeCloseProfit;
        CurrencyId = field.CurrencyId;
        OptionRoyaltyPriceType = field.OptionRoyaltyPriceType;
        AccountId = field.AccountId;
    }
}
