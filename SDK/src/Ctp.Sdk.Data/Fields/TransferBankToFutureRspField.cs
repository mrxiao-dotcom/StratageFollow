namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 银行资金转期货请求响应
/// </summary>
public class TransferBankToFutureRspField
{
    /// <summary>
    /// 响应代码
    /// </summary>
    public string RetCode { get; set; } = string.Empty;
    /// <summary>
    /// 响应信息
    /// </summary>
    public string RetInfo { get; set; } = string.Empty;
    /// <summary>
    /// 资金账户
    /// </summary>
    public string FutureAccount { get; set; } = string.Empty;
    /// <summary>
    /// 转帐金额
    /// </summary>
    public double TradeAmt { get; set; }
    /// <summary>
    /// 应收客户手续费
    /// </summary>
    public double CustFee { get; set; }
    /// <summary>
    /// 币种
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;
}
