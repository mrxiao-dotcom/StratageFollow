using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPBM;

internal class QrySPBMAddOnInterParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<SPBMAddOnInterParameterField>(context, "SPBM附加跨品种抵扣参数查询")
{
    public int ReqQrySPBMAddOnInterParameter(QrySPBMAddOnInterParameterField qrySPBMAddOnInterParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQrySPBMAddOnInterParameter(qrySPBMAddOnInterParameter.GetMapField(), requestId));
    }

    public void OnRspQrySPBMAddOnInterParameter(CThostFtdcSPBMAddOnInterParameterField spbmAddOnInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(spbmAddOnInterParameter, rspInfo, requestId, isLast);
    }
}