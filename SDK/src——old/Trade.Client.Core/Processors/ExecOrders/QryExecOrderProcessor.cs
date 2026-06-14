using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.ExecOrders;
internal class QryExecOrderProcessor(ClientContext context)
 : OnRspQryListResultProcessor<ExecOrderField>(context, "查询执行宣告", VersionType.Multiple)
{
    public void OnRspQryExecOrder(CThostFtdcExecOrderField execOrder, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(execOrder, rspInfo, requestId, isLast);
    }

    public int ReqQryExecOrder(QryExecOrderField qryExecOrder)
    {
        qryExecOrder.BrokerId = GetBrokerId(qryExecOrder.BrokerId);
        qryExecOrder.InvestorId = GetUserId(qryExecOrder.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryExecOrder(qryExecOrder.GetMapField(), requestId));
    }
}