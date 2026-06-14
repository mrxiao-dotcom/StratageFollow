using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;

internal class QryInvestUnitProcessor(ClientContext context)
    : OnRspProcessor<InvestUnitField>(context, "查询投资单元")
{
    public void OnRspQryInvestUnit(CThostFtdcInvestUnitField investUnit, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investUnit, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestUnit(QryInvestUnitField qryInvestUnit)
    {
        qryInvestUnit.BrokerId = GetBrokerId(qryInvestUnit.BrokerId);
        qryInvestUnit.InvestorId = GetUserId(qryInvestUnit.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInvestUnit(qryInvestUnit.GetMapField(), requestId));
    }
}