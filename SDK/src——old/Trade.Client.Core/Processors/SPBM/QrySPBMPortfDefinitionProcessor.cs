using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SPBM;
internal class QrySPBMPortfDefinitionProcessor(ClientContext context)
    : OnRspQryListResultProcessor<SPBMPortfDefinitionField>(context, "查询SPBM组合保证金定义")
{
    public int ReqQrySPBMPortfDefinition(QrySPBMPortfDefinitionField qrySPBMPortfDefinition)
    {
        return FireQryRequest((api, requestId) => api.ReqQrySPBMPortfDefinition(qrySPBMPortfDefinition.GetMapField(), requestId));
    }

    public void OnRspQrySPBMPortfDefinition(CThostFtdcSPBMPortfDefinitionField spbmPortfDefinition, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(spbmPortfDefinition, rspInfo, requestId, isLast);
    }
}