using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;

internal class QryMaxOrderVolumeProcessor(ClientContext context)
 : OnRspQryListResultProcessor<QryMaxOrderVolumeField>(context, "查询最大报单数量", VersionType.Multiple)
{
    public void OnRspQryMaxOrderVolume(CThostFtdcQryMaxOrderVolumeField maxOrderVolume, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(maxOrderVolume, rspInfo, requestId, isLast);
    }

    public int ReqQryMaxOrderVolume(QryMaxOrderVolumeField qryMaxOrderVolume)
    {
        qryMaxOrderVolume.BrokerId = GetBrokerId(qryMaxOrderVolume.BrokerId);
        qryMaxOrderVolume.InvestorId = GetUserId(qryMaxOrderVolume.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryMaxOrderVolume(qryMaxOrderVolume.GetMapField(), requestId));
    }
}