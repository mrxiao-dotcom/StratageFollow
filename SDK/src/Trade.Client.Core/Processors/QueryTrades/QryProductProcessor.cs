using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class QryProductProcessor(ClientContext context)
    : OnRspQryListResultProcessor<ProductField>(context, "查询产品", VersionType.Multiple)
{
    public int ReqQryProduct(QryProductField qryProduct)
    {
        return FireQryRequest((api, requestId) => api.ReqQryProduct(qryProduct.GetMapField(), requestId));
    }

    public void OnRspQryProduct(CThostFtdcProductField product, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(product, rspInfo, requestId, isLast);
    }
}