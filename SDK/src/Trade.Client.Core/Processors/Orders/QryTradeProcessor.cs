using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Orders;
internal class QryTradeProcessor(ClientContext context)
 : OnRspQryListResultProcessor<TradeField>(context, "查询成交", VersionType.Multiple)
{
    public int ReqQryTrade(QryTradeField qryTrade)
    {
        qryTrade.BrokerId = GetBrokerId(qryTrade.BrokerId);
        qryTrade.InvestorId = GetUserId(qryTrade.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryTrade(qryTrade.GetMapField(), requestId));
    }

    public void OnRspQryTrade(CThostFtdcTradeField trade, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(trade, rspInfo, requestId, isLast);
    }
}
