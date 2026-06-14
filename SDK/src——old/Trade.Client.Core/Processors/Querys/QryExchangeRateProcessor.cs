using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;
internal class QryExchangeRateProcessor(ClientContext context)
    : OnRspProcessor<ExchangeRateField>(context, "查询汇率", VersionType.Multiple)
{
    public int ReqQryExchangeRate(QryExchangeRateField qryExchangeRate)
    {
        qryExchangeRate.BrokerId = GetBrokerId(qryExchangeRate.BrokerId);

        return FireQryRequest((api, requestId) => api.ReqQryExchangeRate(qryExchangeRate.GetMapField(), requestId));
    }

    public void OnRspQryExchangeRate(CThostFtdcExchangeRateField exchangeRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(exchangeRate, rspInfo, requestId, isLast);
    }
}