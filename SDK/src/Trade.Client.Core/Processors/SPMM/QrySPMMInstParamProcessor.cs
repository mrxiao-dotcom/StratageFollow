using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPMM;
internal class QrySPMMInstParamProcessor(ClientContext context)
    : OnRspQryListResultProcessor<SPMMInstParamField>(context, "SPMM合约参数查询")
{
    public int ReqQrySPMMInstParam(QrySPMMInstParamField qrySPMMInstParam)
    {
        return FireQryRequest((api, requestId) => api.ReqQrySPMMInstParam(qrySPMMInstParam.GetMapField(), requestId));
    }

    public void OnRspQrySPMMInstParam(CThostFtdcSPMMInstParamField spmmInstParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(spmmInstParam, rspInfo, requestId, isLast);
    }
}