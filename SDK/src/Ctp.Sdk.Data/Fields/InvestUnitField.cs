using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资单元
/// </summary>
public class InvestUnitField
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
    /// 投资单元代码
    /// </summary>
    public string InvestUnitId { get; set; } = string.Empty;
    /// <summary>
    /// 投资者单元名称
    /// </summary>
    public string InvestorUnitName { get; set; } = string.Empty;
    /// <summary>
    /// 投资者分组代码
    /// </summary>
    public string InvestorGroupId { get; set; } = string.Empty;
    /// <summary>
    /// 手续费率模板代码
    /// </summary>
    public string CommModelId { get; set; } = string.Empty;
    /// <summary>
    /// 保证金率模板代码
    /// </summary>
    public string MarginModelId { get; set; } = string.Empty;
    /// <summary>
    /// 资金账号
    /// </summary>
    public string AccountId { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;

    /// <summary>
    /// 无参构造函数
    /// </summary>
    public InvestUnitField()
    {
    }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="investUnit"></param>
    public InvestUnitField(CThostFtdcInvestUnitField investUnit)
    {
        BrokerId = investUnit.BrokerId;
        InvestorId = investUnit.InvestorId;
        InvestUnitId = investUnit.InvestUnitId;
        InvestorUnitName = investUnit.InvestorUnitName;
        InvestorGroupId = investUnit.InvestorGroupId;
        CommModelId = investUnit.CommModelId;
        MarginModelId = investUnit.MarginModelId;
        AccountId = investUnit.AccountId;
        CurrencyId = investUnit.CurrencyId;
    }
}
