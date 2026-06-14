using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.ParkedOrders;

internal class QryParkedOrderActionProcessor(ClientContext context)
    : OnRspQryListResultProcessor<ParkedOrderActionField>(context, "查询预埋撤单", VersionType.Multiple)
{
    public int ReqQryParkedOrderAction(QryParkedOrderActionField qryParkedOrderAction)
    {
        qryParkedOrderAction.BrokerId = GetBrokerId(qryParkedOrderAction.BrokerId);
        qryParkedOrderAction.InvestorId = GetUserId(qryParkedOrderAction.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryParkedOrderAction(qryParkedOrderAction.GetMapField(), requestId));
    }

    public void OnRspQryParkedOrderAction(CThostFtdcParkedOrderActionField parkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(parkedOrderAction, rspInfo, requestId, isLast);
    }
}