using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPBM;
internal class QrySPBMOptionParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<SPBMOptionParameterField>(context, "查询SPBM期权合约参数")
{
    public int ReqQrySPBMOptionParameter(QrySPBMOptionParameterField qrySPBMOptionParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQrySPBMOptionParameter(qrySPBMOptionParameter.GetMapField(), requestId));
    }

    public void OnRspQrySPBMOptionParameter(CThostFtdcSPBMOptionParameterField spbmOptionParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(spbmOptionParameter, rspInfo, requestId, isLast);
    }
}