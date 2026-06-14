using Ctp.Sdk.Data.Structs;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 资金账户口令变更域
/// </summary>
public class TradingAccountPasswordUpdateField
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
    /// 原来的口令
    /// </summary>
    public string OldPassword { get; set; } = string.Empty;
    /// <summary>
    /// 新的口令
    /// </summary>
    public string NewPassword { get; set; } = string.Empty;
    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyId { get; set; } = string.Empty;

    /// <summary>
    /// 构造函数
    /// </summary>
    public TradingAccountPasswordUpdateField() { }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tradingAccountPasswordUpdate"></param>
    public TradingAccountPasswordUpdateField(CThostFtdcTradingAccountPasswordUpdateField tradingAccountPasswordUpdate)
    {
        BrokerId = tradingAccountPasswordUpdate.BrokerId;
        AccountId = tradingAccountPasswordUpdate.AccountId;
        OldPassword = tradingAccountPasswordUpdate.OldPassword;
        NewPassword = tradingAccountPasswordUpdate.NewPassword;
        CurrencyId = tradingAccountPasswordUpdate.CurrencyId;
    }

    /// <summary>
    /// 获取映射字段
    /// </summary>
    /// <returns></returns>
    public CThostFtdcTradingAccountPasswordUpdateField GetMapField()
    {
        return new CThostFtdcTradingAccountPasswordUpdateField
        {
            BrokerId = BrokerId,
            AccountId = AccountId,
            OldPassword = OldPassword,
            NewPassword = NewPassword,
            CurrencyId = CurrencyId
        };
    }
}
