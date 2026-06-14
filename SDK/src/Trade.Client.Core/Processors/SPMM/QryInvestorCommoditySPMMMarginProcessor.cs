using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPMM;
internal class QryInvestorCommoditySPMMMarginProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorCommoditySPMMMarginField>(context, "投资者商品群SPMM记录查询")
{
    public int ReqQryInvestorCommoditySPMMMargin(QryInvestorCommoditySPMMMarginField qryInvestorCommoditySPMMMargin)
    {
        return FireQryRequest((api, requestId) => api.ReqQryInvestorCommoditySPMMMargin(qryInvestorCommoditySPMMMargin.GetMapField(), requestId));
    }

    public void OnRspQryInvestorCommoditySPMMMargin(CThostFtdcInvestorCommoditySPMMMarginField investorCommoditySPMMMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorCommoditySPMMMargin, rspInfo, requestId, isLast);
    }
}
