using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;
internal class QrySecAgentTradeInfoProcessor(ClientContext context)
    : OnRspProcessor<SecAgentTradeInfoField>(context, "查询二级代理商交易信息")
{
    public int ReqQrySecAgentTradeInfo(QrySecAgentTradeInfoField qrySecAgentTradeInfo)
    {
        qrySecAgentTradeInfo.BrokerId = GetBrokerId(qrySecAgentTradeInfo.BrokerId);

        return FireQryRequest((api, requestId) => api.ReqQrySecAgentTradeInfo(qrySecAgentTradeInfo.GetMapField(), requestId));
    }

    public void OnRspQrySecAgentTradeInfo(CThostFtdcSecAgentTradeInfoField secAgentTradeInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(secAgentTradeInfo, rspInfo, requestId, isLast);
    }
}