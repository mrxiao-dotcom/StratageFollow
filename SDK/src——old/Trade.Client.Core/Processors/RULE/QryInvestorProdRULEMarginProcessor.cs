using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RULE;
internal class QryInvestorProdRULEMarginProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorProdRULEMarginField>(context, "投资者产品RULE保证金查询")
{
    public int ReqQryInvestorProdRULEMargin(QryInvestorProdRULEMarginField qryInvestorProdRULEMargin)
    {
        return FireQryRequest((api, requestId) => api.ReqQryInvestorProdRULEMargin(qryInvestorProdRULEMargin.GetMapField(), requestId));
    }

    public void OnRspQryInvestorProdRULEMargin(CThostFtdcInvestorProdRULEMarginField investorProdRULEMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorProdRULEMargin, rspInfo, requestId, isLast);
    }
}