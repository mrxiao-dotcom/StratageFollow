using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Quotes;

/// <summary>
/// 报价录入处理器
/// </summary>
internal class QuoteInsertProcessor(ClientContext context)
 : OnRspProcessor<InputQuoteField>(context, "报价录入", VersionType.Multiple)
{
    /// <summary>
    /// 报价录入请求
    /// </summary>
    /// <param name="inputQuote">报价录入信息</param>
    /// <returns>请求编号</returns>
    public int ReqQuoteInsert(InputQuoteField inputQuote)
    {
        inputQuote.BrokerId = GetBrokerId(inputQuote.BrokerId);
        inputQuote.InvestorId = GetUserId(inputQuote.InvestorId);

        return FireRequest((api, requestId) => api.ReqQuoteInsert(inputQuote.GetMapField(), requestId));
    }

    /// <summary>
    /// 报价录入请求响应
    /// </summary>
    public void OnRspQuoteInsert(CThostFtdcInputQuoteField inputQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(inputQuote, rspInfo, requestId, isLast);
    }

    /// <summary>
    /// 报价录入错误回报
    /// </summary>
    public void OnErrRtnQuoteInsert(CThostFtdcInputQuoteField inputQuote, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        _context.LogInformation("报价录入错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
             rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }
}