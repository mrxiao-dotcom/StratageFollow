using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者新型组合保证金系数
/// </summary>
public class InvestorPortfMarginRatioField
{
    /// <summary>
    /// 投资者范围
    /// </summary>
    public InvestorRangeType InvestorRange { get; set; }
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 会员对投资者收取的保证金和交易所对投资者收取的保证金的比例
    /// </summary>
    public double MarginRatio { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public InvestorPortfMarginRatioField() { }

    /// <summary> 
    /// 构造函数
    /// </summary>
    public InvestorPortfMarginRatioField(CThostFtdcInvestorPortfMarginRatioField investorPortfMarginRatio)
    {
        InvestorRange = investorPortfMarginRatio.InvestorRange;
        BrokerId = investorPortfMarginRatio.BrokerId;
        InvestorId = investorPortfMarginRatio.InvestorId;
        ExchangeId = investorPortfMarginRatio.ExchangeId;
        MarginRatio = investorPortfMarginRatio.MarginRatio;
    }
}
