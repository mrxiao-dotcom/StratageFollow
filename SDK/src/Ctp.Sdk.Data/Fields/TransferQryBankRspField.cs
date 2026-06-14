namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询银行资金请求响应
/// </summary>
public class TransferQryBankRspField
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
    /// 银行余额
    /// </summary>
    public double TradeAmt { get; set; }
    /// <summary>
    /// 银行可用余额
    /// </summary>
    public double UseAmt { get; set; }
    /// <summary>
    /// 银行可取余额
    /// </summary>
    public double FetchAmt { get; set; }
    /// <summary>
    /// 币种
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;
}
