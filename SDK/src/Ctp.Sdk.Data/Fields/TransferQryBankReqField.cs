using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询银行资金请求，TradeCode=204002
/// </summary>
public class TransferQryBankReqField
{
    /// <summary>
    /// 期货资金账户
    /// </summary>
    public string FutureAccount { get; set; } = string.Empty;
    /// <summary>
    /// 密码标志
    /// </summary>
    public FuturePwdFlagType FuturePwdFlag { get; set; }
    /// <summary>
    /// 密码
    /// </summary>
    public string FutureAccPwd { get; set; } = string.Empty;
    /// <summary>
    /// 币种：RMB-人民币 USD-美圆 HKD-港元
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;
}
