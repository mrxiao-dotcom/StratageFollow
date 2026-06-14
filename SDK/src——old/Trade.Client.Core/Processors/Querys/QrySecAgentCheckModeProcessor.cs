using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;
internal class QrySecAgentCheckModeProcessor(ClientContext context)
    : OnRspProcessor<SecAgentCheckModeField>(context, "查询二级代理商资金校验模式")
{
    public int ReqQrySecAgentCheckMode(QrySecAgentCheckModeField qrySecAgentCheckMode)
    {
        qrySecAgentCheckMode.BrokerId = GetBrokerId(qrySecAgentCheckMode.BrokerId);
        qrySecAgentCheckMode.InvestorId = GetUserId(qrySecAgentCheckMode.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQrySecAgentCheckMode(qrySecAgentCheckMode.GetMapField(), requestId));
    }

    public void OnRspQrySecAgentCheckMode(CThostFtdcSecAgentCheckModeField secAgentCheckMode, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(secAgentCheckMode, rspInfo, requestId, isLast);
    }
}