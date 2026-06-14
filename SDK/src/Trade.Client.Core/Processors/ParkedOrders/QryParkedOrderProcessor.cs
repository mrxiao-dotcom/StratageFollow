using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.ParkedOrders;

internal class QryParkedOrderProcessor(ClientContext context)
    : OnRspQryListResultProcessor<ParkedOrderField>(context, "查询预埋单", VersionType.Multiple)
{
    public int ReqQryParkedOrder(QryParkedOrderField qryParkedOrder)
    {
        qryParkedOrder.BrokerId = GetBrokerId(qryParkedOrder.BrokerId);
        qryParkedOrder.InvestorId = GetUserId(qryParkedOrder.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryParkedOrder(qryParkedOrder.GetMapField(), requestId));
    }

    public void OnRspQryParkedOrder(CThostFtdcParkedOrderField parkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(parkedOrder, rspInfo, requestId, isLast);
    }
}