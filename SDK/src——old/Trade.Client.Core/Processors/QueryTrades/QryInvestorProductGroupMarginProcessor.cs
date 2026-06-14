using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;

internal class QryInvestorProductGroupMarginProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorProductGroupMarginField>(context, "查询投资者品种/跨品种保证金")
{
    public int ReqQryInvestorProductGroupMargin(QryInvestorProductGroupMarginField qryInvestorProductGroupMargin)
    {
        qryInvestorProductGroupMargin.BrokerId = GetBrokerId(qryInvestorProductGroupMargin.BrokerId);
        qryInvestorProductGroupMargin.InvestorId = GetUserId(qryInvestorProductGroupMargin.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInvestorProductGroupMargin(qryInvestorProductGroupMargin.GetMapField(), requestId));
    }

    public void OnRspQryInvestorProductGroupMargin(CThostFtdcInvestorProductGroupMarginField investorProductGroupMargin, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorProductGroupMargin, rspInfo, requestId, isLast);
    }
}