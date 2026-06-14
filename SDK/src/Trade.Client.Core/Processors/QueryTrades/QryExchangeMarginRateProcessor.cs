using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class QryExchangeMarginRateProcessor(ClientContext context)
    : OnRspQryListResultProcessor<ExchangeMarginRateField>(context, "查询交易所保证金率", VersionType.Multiple)
{
    public int ReqQryExchangeMarginRate(QryExchangeMarginRateField qryExchangeMarginRate)
    {
        qryExchangeMarginRate.BrokerId = GetBrokerId(qryExchangeMarginRate.BrokerId);

        return FireQryRequest((api, requestId) => api.ReqQryExchangeMarginRate(qryExchangeMarginRate.GetMapField(), requestId));
    }

    public void OnRspQryExchangeMarginRate(CThostFtdcExchangeMarginRateField exchangeMarginRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(exchangeMarginRate, rspInfo, requestId, isLast);
    }
}