using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Orders;
internal class QryInvestorPositionProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorPositionField>(context, "查询投资者持仓", VersionType.Multiple)
{
    public void OnRspQryInvestorPosition(CThostFtdcInvestorPositionField investorPosition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorPosition, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorPosition(QryInvestorPositionField qryInvestorPosition)
    {
        qryInvestorPosition.BrokerId = GetBrokerId(qryInvestorPosition.BrokerId);
        qryInvestorPosition.InvestorId = GetUserId(qryInvestorPosition.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInvestorPosition(qryInvestorPosition.GetMapField(), requestId));
    }
}
