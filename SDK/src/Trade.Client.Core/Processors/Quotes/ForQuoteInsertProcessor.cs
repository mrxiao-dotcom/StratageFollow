using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Quotes;

/// <summary>
/// 询价录入处理器
/// </summary>
internal class ForQuoteInsertProcessor(ClientContext context)
 : OnRspProcessor<InputForQuoteField>(context, "询价录入", VersionType.Multiple)
{
    /// <summary>
    /// 询价录入请求
    /// </summary>
    /// <param name="inputForQuote">询价录入信息</param>
    /// <returns>请求编号</returns>
    public int ReqForQuoteInsert(InputForQuoteField inputForQuote)
    {
        inputForQuote.BrokerId = GetBrokerId(inputForQuote.BrokerId);
        inputForQuote.InvestorId = GetUserId(inputForQuote.InvestorId);

        return FireRequest((api, requestId) => api.ReqForQuoteInsert(inputForQuote.GetMapField(), requestId));
    }

    /// <summary>
    /// 询价录入请求响应
    /// </summary>
    public void OnRspForQuoteInsert(CThostFtdcInputForQuoteField inputForQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(inputForQuote, rspInfo, requestId, isLast);
    }

    /// <summary>
    /// 询价录入错误回报
    /// </summary>
    public void OnErrRtnForQuoteInsert(CThostFtdcInputForQuoteField inputForQuote, CThostFtdcRspInfoField rspInfo)
    {
        var rspInfoField = new RspInfoField(rspInfo);

        _context.LogInformation("询价录入错误回报:ErrorMsg[{ErrorMsg}],ErrorId[{ErrorId}]",
            rspInfoField.ErrorMsg, rspInfoField.ErrorId);
    }
}