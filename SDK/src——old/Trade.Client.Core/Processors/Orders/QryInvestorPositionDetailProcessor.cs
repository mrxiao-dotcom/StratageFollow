using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Orders;
internal class QryInvestorPositionDetailProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorPositionDetailField>(context, "查询投资者持仓明细", VersionType.Multiple)
{
    public void OnRspQryInvestorPositionDetail(CThostFtdcInvestorPositionDetailField investorPositionDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorPositionDetail, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestorPositionDetail(QryInvestorPositionDetailField qryInvestorPositionDetail)
    {
        qryInvestorPositionDetail.BrokerId = GetBrokerId(qryInvestorPositionDetail.BrokerId);
        qryInvestorPositionDetail.InvestorId = GetUserId(qryInvestorPositionDetail.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInvestorPositionDetail(qryInvestorPositionDetail.GetMapField(), requestId));
    }
}
