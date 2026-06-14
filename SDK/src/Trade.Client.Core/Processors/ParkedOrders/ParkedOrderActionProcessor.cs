using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.ParkedOrders;

internal class ParkedOrderActionProcessor(ClientContext context)
    : OnRspProcessor<ParkedOrderActionField>(context, "预埋撤单录入", VersionType.Multiple)
{
    public int ReqParkedOrderAction(ParkedOrderActionField parkedOrderAction)
    {
        parkedOrderAction.BrokerId = GetBrokerId(parkedOrderAction.BrokerId);
        parkedOrderAction.InvestorId = GetUserId(parkedOrderAction.InvestorId);

        return FireRequest((api, requestId) => api.ReqParkedOrderAction(parkedOrderAction.GetMapField(), requestId));
    }

    public void OnRspParkedOrderAction(CThostFtdcParkedOrderActionField parkedOrderAction, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(parkedOrderAction, rspInfo, requestId, isLast);
    }
}