using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Notifications;
internal class QryTradingNoticeProcessor(ClientContext context)
    : OnRspQryListResultProcessor<TradingNoticeField>(context, "查询交易通知")
{
    public int ReqQryTradingNotice(QryTradingNoticeField qryTradingNotice)
    {
        qryTradingNotice.BrokerId = GetBrokerId(qryTradingNotice.BrokerId);
        qryTradingNotice.InvestorId = GetUserId(qryTradingNotice.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryTradingNotice(qryTradingNotice.GetMapField(), requestId));
    }

    public void OnRspQryTradingNotice(CThostFtdcTradingNoticeField tradingNotice, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(tradingNotice, rspInfo, requestId, isLast);
    }
}