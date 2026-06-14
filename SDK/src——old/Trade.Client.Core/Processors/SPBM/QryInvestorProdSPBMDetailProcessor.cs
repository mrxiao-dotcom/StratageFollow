using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPBM;
internal class QryInvestorProdSPBMDetailProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorProdSPBMDetailField>(context, "查询投资者产品SPBM明细")
{
    public int ReqQryInvestorProdSPBMDetail(QryInvestorProdSPBMDetailField qryInvestorProdSPBMDetail)
    {
        qryInvestorProdSPBMDetail.BrokerId = GetBrokerId(qryInvestorProdSPBMDetail.BrokerId);
        qryInvestorProdSPBMDetail.InvestorId = GetUserId(qryInvestorProdSPBMDetail.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInvestorProdSPBMDetail(qryInvestorProdSPBMDetail.GetMapField(), requestId));
    }

    public void OnRspQryInvestorProdSPBMDetail(CThostFtdcInvestorProdSPBMDetailField investorProdSPBMDetail, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorProdSPBMDetail, rspInfo, requestId, isLast);
    }
}