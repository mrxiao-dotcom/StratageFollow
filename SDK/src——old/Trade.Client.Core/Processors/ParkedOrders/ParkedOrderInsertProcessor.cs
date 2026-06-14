using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.ParkedOrders;

internal class ParkedOrderInsertProcessor(ClientContext context)
    : OnRspProcessor<ParkedOrderField>(context, "预埋单录入", VersionType.Multiple)
{
    public int ReqParkedOrderInsert(ParkedOrderField parkedOrder)
    {
        parkedOrder.BrokerId = GetBrokerId(parkedOrder.BrokerId);
        parkedOrder.InvestorId = GetUserId(parkedOrder.InvestorId);

        return FireRequest((api, requestId) => api.ReqParkedOrderInsert(parkedOrder.GetMapField(), requestId));
    }

    public void OnRspParkedOrderInsert(CThostFtdcParkedOrderField parkedOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(parkedOrder, rspInfo, requestId, isLast);
    }
}