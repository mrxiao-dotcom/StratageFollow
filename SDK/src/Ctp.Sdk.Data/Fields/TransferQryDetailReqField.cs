namespace Ctp.Sdk.Data.Fields;

/// <summary>
/// 查询银行交易明细请求，TradeCode=204999
/// </summary>
public class TransferQryDetailReqField
{
    /// <summary>
    /// 期货资金账户
    /// </summary>
    public string FutureAccount { get; set; } = string.Empty;
}
