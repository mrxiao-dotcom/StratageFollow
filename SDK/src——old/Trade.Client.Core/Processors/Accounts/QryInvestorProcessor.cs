using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Accounts;
internal class QryInvestorProcessor(ClientContext context) :
    OnRspProcessor<InvestorField>(context, "投资者信息查询请求")
{
    public void OnRspQryInvestor(CThostFtdcInvestorField investor, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investor, rspInfo, requestId, isLast);
    }

    public int ReqQryInvestor(QryInvestorField qryInvestor)
    {
        qryInvestor.BrokerId = GetBrokerId(qryInvestor.BrokerId);
        qryInvestor.InvestorId = GetUserId(qryInvestor.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInvestor(qryInvestor.GetMapField(), requestId));
    }
}