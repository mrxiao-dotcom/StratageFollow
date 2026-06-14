using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RCAMS;
internal class QryInvestorProdRCAMSMarginProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorProdRCAMSMarginField>(context, "投资者产品RCAMS保证金查询")
{
    public int ReqQryInvestorProdRCAMSMargin(QryInvestorProdRCAMSMarginField qryInvestorProdRCAMSMargin)
    {
        return FireQryRequest((api, requestId) => api.ReqQryInvestorProdRCAMSMargin(qryInvestorProdRCAMSMargin.GetMapField(), requestId));
    }

    public void OnRspQryInvestorProdRCAMSMargin(CThostFtdcInvestorProdRCAMSMarginField investorProdRCAMSMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorProdRCAMSMargin, rspInfo, requestId, isLast);
    }
}