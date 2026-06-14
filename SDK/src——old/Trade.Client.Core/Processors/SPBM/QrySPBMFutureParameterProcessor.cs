using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPBM;
internal class QrySPBMFutureParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<SPBMFutureParameterField>(context, "查询SPBM期货合约参数")
{
    public int ReqQrySPBMFutureParameter(QrySPBMFutureParameterField qrySPBMFutureParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQrySPBMFutureParameter(qrySPBMFutureParameter.GetMapField(), requestId));
    }

    public void OnRspQrySPBMFutureParameter(CThostFtdcSPBMFutureParameterField spbmFutureParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(spbmFutureParameter, rspInfo, requestId, isLast);
    }
}
