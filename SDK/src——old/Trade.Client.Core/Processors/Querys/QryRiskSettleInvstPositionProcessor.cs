using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;

internal class QryRiskSettleInvstPositionProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RiskSettleInvstPositionField>(context, "查询风险结算投资者持仓")
{
    public int ReqQryRiskSettleInvstPosition(QryRiskSettleInvstPositionField qryRiskSettleInvstPosition)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRiskSettleInvstPosition(qryRiskSettleInvstPosition.GetMapField(), requestId));
    }

    public void OnRspQryRiskSettleInvstPosition(CThostFtdcRiskSettleInvstPositionField riskSettleInvstPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(riskSettleInvstPosition, rspInfo, requestId, isLast);
    }
}