using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.CombActions;
internal class QryInvestorPositionCombineDetailProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorPositionCombineDetailField>(context, "查询投资者持仓明细", VersionType.Multiple)
{
    public int ReqQryInvestorPositionCombineDetail(QryInvestorPositionCombineDetailField qryInvestorPositionCombineDetail)
    {
        qryInvestorPositionCombineDetail.BrokerId = GetBrokerId(qryInvestorPositionCombineDetail.BrokerId);
        qryInvestorPositionCombineDetail.InvestorId = GetUserId(qryInvestorPositionCombineDetail.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInvestorPositionCombineDetail(qryInvestorPositionCombineDetail.GetMapField(), requestId));
    }

    public void OnRspQryInvestorPositionCombineDetail(CThostFtdcInvestorPositionCombineDetailField investorPositionCombineDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorPositionCombineDetail, rspInfo, requestId, isLast);
    }

}
