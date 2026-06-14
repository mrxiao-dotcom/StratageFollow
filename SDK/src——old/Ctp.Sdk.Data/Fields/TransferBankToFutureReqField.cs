using Ctp.Sdk.Data.Enums;

namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 银行资金转期货请求，TradeCode=202001
/// </summary>
public class TransferBankToFutureReqField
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
    /// 转账金额
    /// </summary>
    public double TradeAmt { get; set; }
    /// <summary>
    /// 客户手续费
    /// </summary>
    public double CustFee { get; set; }
    /// <summary>
    /// 币种：RMB-人民币 USD-美圆 HKD-港元
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;
}
