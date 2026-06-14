using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class QryExchangeMarginRateAdjustProcessor(ClientContext context)
    : OnRspQryListResultProcessor<ExchangeMarginRateAdjustField>(context, "查询交易所调整保证金率", VersionType.Multiple)
{
    public int ReqQryExchangeMarginRateAdjust(QryExchangeMarginRateAdjustField qryExchangeMarginRateAdjust)
    {
        qryExchangeMarginRateAdjust.BrokerId = GetBrokerId(qryExchangeMarginRateAdjust.BrokerId);

        return FireQryRequest((api, requestId) => api.ReqQryExchangeMarginRateAdjust(qryExchangeMarginRateAdjust.GetMapField(), requestId));
    }

    public void OnRspQryExchangeMarginRateAdjust(CThostFtdcExchangeMarginRateAdjustField exchangeMarginRateAdjust, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(exchangeMarginRateAdjust, rspInfo, requestId, isLast);
    }
}