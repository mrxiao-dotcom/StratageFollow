using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPBM;
internal class QrySPBMInterParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<SPBMInterParameterField>(context, "查询SPBM品种间参数")
{
    public int ReqQrySPBMInterParameter(QrySPBMInterParameterField qrySPBMInterParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQrySPBMInterParameter(qrySPBMInterParameter.GetMapField(), requestId));
    }

    public void OnRspQrySPBMInterParameter(CThostFtdcSPBMInterParameterField spbmInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(spbmInterParameter, rspInfo, requestId, isLast);
    }
}