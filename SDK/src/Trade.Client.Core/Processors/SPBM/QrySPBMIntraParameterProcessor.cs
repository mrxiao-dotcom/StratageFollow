using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPBM;
internal class QrySPBMIntraParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<SPBMIntraParameterField>(context, "查询SPBM品种内参数")
{
    public int ReqQrySPBMIntraParameter(QrySPBMIntraParameterField qrySPBMIntraParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQrySPBMIntraParameter(qrySPBMIntraParameter.GetMapField(), requestId));
    }

    public void OnRspQrySPBMIntraParameter(CThostFtdcSPBMIntraParameterField spbmIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(spbmIntraParameter, rspInfo, requestId, isLast);
    }
}