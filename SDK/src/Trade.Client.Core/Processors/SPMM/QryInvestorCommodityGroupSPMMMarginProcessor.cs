using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPMM;
internal class QryInvestorCommodityGroupSPMMMarginProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorCommodityGroupSPMMMarginField>(context, "投资者商品群SPMM记录查询")
{
    public int ReqQryInvestorCommodityGroupSPMMMargin(QryInvestorCommodityGroupSPMMMarginField qryInvestorCommodityGroupSPMMMargin)
    {
        return FireQryRequest((api, requestId) => api.ReqQryInvestorCommodityGroupSPMMMargin(qryInvestorCommodityGroupSPMMMargin.GetMapField(), requestId));
    }

    public void OnRspQryInvestorCommodityGroupSPMMMargin(CThostFtdcInvestorCommodityGroupSPMMMarginField investorCommodityGroupSPMMMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorCommodityGroupSPMMMargin, rspInfo, requestId, isLast);
    }
}