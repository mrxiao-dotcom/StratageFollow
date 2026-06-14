using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class QryExchangeProcessor(ClientContext context)
    : OnRspQryListResultProcessor<ExchangeField>(context, "查询交易所")
{
    public int ReqQryExchange(QryExchangeField qryExchange)
    {
        return FireQryRequest((api, requestId) => api.ReqQryExchange(qryExchange.GetMapField(), requestId));
    }

    public void OnRspQryExchange(CThostFtdcExchangeField exchange, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(exchange, rspInfo, requestId, isLast);
    }
}