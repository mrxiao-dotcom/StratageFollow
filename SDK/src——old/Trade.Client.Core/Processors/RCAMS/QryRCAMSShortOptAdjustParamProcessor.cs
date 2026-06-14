using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RCAMS;
internal class QryRCAMSShortOptAdjustParamProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RCAMSShortOptAdjustParamField>(context, "RCAMS空头期权风险调整参数查询")
{
    public int ReqQryRCAMSShortOptAdjustParam(QryRCAMSShortOptAdjustParamField qryRCAMSShortOptAdjustParam)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRCAMSShortOptAdjustParam(qryRCAMSShortOptAdjustParam.GetMapField(), requestId));
    }

    public void OnRspQryRCAMSShortOptAdjustParam(CThostFtdcRCAMSShortOptAdjustParamField rcamsShortOptAdjustParam, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rcamsShortOptAdjustParam, rspInfo, requestId, isLast);
    }
}