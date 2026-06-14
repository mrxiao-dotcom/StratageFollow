using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RCAMS;
internal class QryRCAMSIntraParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RCAMSIntraParameterField>(context, "RCAMS品种内风险对冲参数查询")
{
    public int ReqQryRCAMSIntraParameter(QryRCAMSIntraParameterField qryRCAMSIntraParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRCAMSIntraParameter(qryRCAMSIntraParameter.GetMapField(), requestId));
    }

    public void OnRspQryRCAMSIntraParameter(CThostFtdcRCAMSIntraParameterField rcamsIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rcamsIntraParameter, rspInfo, requestId, isLast);
    }
}