using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Quotes;
internal class QryQuoteProcessor(ClientContext context)
 : OnRspQryListResultProcessor<QuoteField>(context, "查询报价", VersionType.Multiple)
{
    public void OnRspQryQuote(CThostFtdcQuoteField quote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(quote, rspInfo, requestId, isLast);
    }

    public int ReqQryQuote(QryQuoteField qryQuote)
    {
        qryQuote.BrokerId = GetBrokerId(qryQuote.BrokerId);
        qryQuote.InvestorId = GetUserId(qryQuote.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryQuote(qryQuote.GetMapField(), requestId));
    }
}