using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPMM;
internal class QrySPMMProductParamProcessor(ClientContext context)
    : OnRspQryListResultProcessor<SPMMProductParamField>(context, "SPMM产品参数查询")
{
    public int ReqQrySPMMProductParam(QrySPMMProductParamField qrySPMMProductParam)
    {
        return FireQryRequest((api, requestId) => api.ReqQrySPMMProductParam(qrySPMMProductParam.GetMapField(), requestId));
    }

    public void OnRspQrySPMMProductParam(CThostFtdcSPMMProductParamField spmmProductParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(spmmProductParam, rspInfo, requestId, isLast);
    }
}