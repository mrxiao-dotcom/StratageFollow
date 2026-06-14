using Ctp.Sdk.Data.Enums;
using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 投资者新组保设置
/// </summary>
public class InvestorPortfSettingField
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
    /// 投资者编号
    /// </summary>
    public string InvestorId { get; set; } = string.Empty;
    /// <summary>
    /// 投机套保标志
    /// </summary>
    public HedgeFlagType HedgeFlag { get; set; }
    /// <summary>
    /// 是否开启新组保
    /// </summary>
    public int UsePortf { get; set; }

    /// <summary>
    /// 默认构造函数
    /// </summary>
    public InvestorPortfSettingField() { }
    /// <summary>
    /// 结构体转换构造函数
    /// </summary>
    /// <param name="field">CThostFtdcInvestorPortfSettingField结构体</param>
    public InvestorPortfSettingField(CThostFtdcInvestorPortfSettingField field)
    {
        ExchangeId = field.ExchangeId;
        BrokerId = field.BrokerId;
        InvestorId = field.InvestorId;
        HedgeFlag = field.HedgeFlag;
        UsePortf = field.UsePortf;
    }
}