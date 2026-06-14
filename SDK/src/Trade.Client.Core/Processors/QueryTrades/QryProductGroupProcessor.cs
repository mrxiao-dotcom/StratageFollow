using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;

internal class QryProductGroupProcessor(ClientContext context)
    : OnRspQryListResultProcessor<ProductGroupField>(context, "查询产品组", VersionType.Multiple)
{
    public int ReqQryProductGroup(QryProductGroupField qryProductGroup)
    {
        return FireQryRequest((api, requestId) => api.ReqQryProductGroup(qryProductGroup.GetMapField(), requestId));
    }

    public void OnRspQryProductGroup(CThostFtdcProductGroupField productGroup, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(productGroup, rspInfo, requestId, isLast);
    }
}