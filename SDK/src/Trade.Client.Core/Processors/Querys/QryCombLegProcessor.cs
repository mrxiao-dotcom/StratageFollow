using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;

internal class QryCombLegProcessor(ClientContext context)
    : OnRspQryListResultProcessor<CombLegField>(context, "组合腿信息查询")
{
    public int ReqQryCombLeg(QryCombLegField qryCombLeg)
    {
        return FireQryRequest((api, requestId) => api.ReqQryCombLeg(qryCombLeg.GetMapField(), requestId));
    }

    public void OnRspQryCombLeg(CThostFtdcCombLegField combLeg, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(combLeg, rspInfo, requestId, isLast);
    }
} 