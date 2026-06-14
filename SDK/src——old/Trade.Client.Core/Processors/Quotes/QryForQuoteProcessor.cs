using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Quotes;
internal class QryForQuoteProcessor(ClientContext context)
 : OnRspQryListResultProcessor<ForQuoteField>(context, "查询询价", VersionType.Multiple)
{
    public void OnRspQryForQuote(CThostFtdcForQuoteField forQuote, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(forQuote, rspInfo, requestId, isLast);
    }

    public int ReqQryForQuote(QryForQuoteField qryForQuote)
    {
        qryForQuote.BrokerId = GetBrokerId(qryForQuote.BrokerId);
        qryForQuote.InvestorId = GetUserId(qryForQuote.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryForQuote(qryForQuote.GetMapField(), requestId));
    }
}