using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RCAMS;

internal class QryRCAMSInvestorCombPositionProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RCAMSInvestorCombPositionField>(context, "RCAMS投资者组合持仓查询")
{
    public int ReqQryRCAMSInvestorCombPosition(QryRCAMSInvestorCombPositionField qryRCAMSInvestorCombPosition)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRCAMSInvestorCombPosition(qryRCAMSInvestorCombPosition.GetMapField(), requestId));
    }

    public void OnRspQryRCAMSInvestorCombPosition(CThostFtdcRCAMSInvestorCombPositionField rcamsInvestorCombPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rcamsInvestorCombPosition, rspInfo, requestId, isLast);
    }
}