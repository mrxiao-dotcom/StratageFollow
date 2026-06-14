using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Banks;
internal class QryAccountregisterProcessor(ClientContext context) :
    OnRspProcessor<AccountregisterField>(context, "查询银期签约关系")
{
    public void OnRspQryAccountregister(CThostFtdcAccountregisterField accountregister, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(accountregister, rspInfo, requestId, isLast);
    }

    public int ReqQryAccountregister(QryAccountregisterField qryAccountregister)
    {
        qryAccountregister.BrokerId = GetBrokerId(qryAccountregister.BrokerId);
        qryAccountregister.AccountId = GetUserId(qryAccountregister.AccountId);

        return FireQryRequest((api, requestId) => api.ReqQryAccountregister(qryAccountregister.GetMapField(), requestId));
    }
}