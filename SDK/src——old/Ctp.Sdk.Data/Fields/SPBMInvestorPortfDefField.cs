using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者套餐选择
/// </summary>
public class SPBMInvestorPortfDefField
{
    /// <summary>
    /// 交易所代码
    /// </summary>
    public string ExchangeId { get; set; } = string.Empty;
    /// <summary>
    /// 经纪公司代码
    /// </summary>
    public string BrokerId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者代码
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 组合保证金套餐代码
    /// </summary>
    public int PortfolioDefId { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMInvestorPortfDefField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    public SPBMInvestorPortfDefField(CThostFtdcSPBMInvestorPortfDefField spbmInvestorPortfDef)
    {
        ExchangeId = spbmInvestorPortfDef.ExchangeId;
        BrokerId = spbmInvestorPortfDef.BrokerId;
        InvestorId = spbmInvestorPortfDef.InvestorId;
        PortfolioDefId = spbmInvestorPortfDef.PortfolioDefId;
    }
}
