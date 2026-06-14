using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;
internal class QryProductExchRateProcessor(ClientContext context)
    : OnRspQryListResultProcessor<ProductExchRateField>(context, "查询产品汇率", VersionType.Multiple)
{
    public int ReqQryProductExchRate(QryProductExchRateField qryProductExchRate)
    {
        return FireQryRequest((api, requestId) => api.ReqQryProductExchRate(qryProductExchRate.GetMapField(), requestId));
    }

    public void OnRspQryProductExchRate(CThostFtdcProductExchRateField productExchRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(productExchRate, rspInfo, requestId, isLast);
    }
}