using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RCAMS;
internal class QryRCAMSCombProductInfoProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RCAMSCombProductInfoField>(context, "RCAMS产品组合信息查询")
{
    public int ReqQryRCAMSCombProductInfo(QryRCAMSCombProductInfoField qryRCAMSCombProductInfo)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRCAMSCombProductInfo(qryRCAMSCombProductInfo.GetMapField(), requestId));
    }

    public void OnRspQryRCAMSCombProductInfo(CThostFtdcRCAMSCombProductInfoField rcamsCombProductInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rcamsCombProductInfo, rspInfo, requestId, isLast);
    }
}