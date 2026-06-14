using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Notifications;
internal class QryNoticeProcessor(ClientContext context)
    : OnRspQryListResultProcessor<NoticeField>(context, "查询客户通知")
{
    public int ReqQryNotice(QryNoticeField qryNotice)
    {
        qryNotice.BrokerId = GetBrokerId(qryNotice.BrokerId);
        return FireQryRequest((api, requestId) => api.ReqQryNotice(qryNotice.GetMapField(), requestId));
    }

    public void OnRspQryNotice(CThostFtdcNoticeField notice, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(notice, rspInfo, requestId, isLast);
    }
}
