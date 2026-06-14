using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;

internal class QrySecAgentACIdMapProcessor(ClientContext context) :
    OnRspProcessor<SecAgentACIdMapField>(context, "二级代理操作员银期权限查询请求")
{
    public void OnRspQrySecAgentACIdMap(CThostFtdcSecAgentACIdMapField secAgentACIdMap, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(secAgentACIdMap, rspInfo, requestId, isLast);
    }

    public int ReqQrySecAgentACIdMap(QrySecAgentACIdMapField qrySecAgentACIdMap)
    {
        qrySecAgentACIdMap.BrokerId = GetBrokerId(qrySecAgentACIdMap.BrokerId);
        qrySecAgentACIdMap.UserId = GetUserId(qrySecAgentACIdMap.UserId);

        return FireQryRequest((api, requestId) => api.ReqQrySecAgentACIdMap(qrySecAgentACIdMap.GetMapField(), requestId));
    }
}