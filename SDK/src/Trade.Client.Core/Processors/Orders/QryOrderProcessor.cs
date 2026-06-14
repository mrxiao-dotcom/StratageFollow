using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Orders;
internal class QryOrderProcessor(ClientContext context)
 : OnRspQryListResultProcessor<OrderField>(context, "查询报单", VersionType.Multiple)
{
    public void OnRspQryOrder(CThostFtdcOrderField order, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(order, rspInfo, requestId, isLast);
    }

    public int ReqQryOrder(QryOrderField qryOrder)
    {
        qryOrder.BrokerId = GetBrokerId(qryOrder.BrokerId);
        qryOrder.InvestorId = GetUserId(qryOrder.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryOrder(qryOrder.GetMapField(), requestId));
    }
}
