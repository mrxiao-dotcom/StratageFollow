using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;

internal class QryEWarrantOffsetProcessor(ClientContext context)
    : OnRspQryListResultProcessor<EWarrantOffsetField>(context, "查询电子仓单偏移", VersionType.Multiple)
{
    public int ReqQryEWarrantOffset(QryEWarrantOffsetField qryEWarrantOffset)
    {
        qryEWarrantOffset.BrokerId = GetBrokerId(qryEWarrantOffset.BrokerId);
        qryEWarrantOffset.InvestorId = GetUserId(qryEWarrantOffset.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryEWarrantOffset(qryEWarrantOffset.GetMapField(), requestId));
    }

    public void OnRspQryEWarrantOffset(CThostFtdcEWarrantOffsetField eWarrantOffset, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(eWarrantOffset, rspInfo, requestId, isLast);
    }
}