using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RULE;
internal class QryRULEIntraParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RULEIntraParameterField>(context, "RULE品种内风险对冲参数查询")
{
    public int ReqQryRULEIntraParameter(QryRULEIntraParameterField qryRULEIntraParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRULEIntraParameter(qryRULEIntraParameter.GetMapField(), requestId));
    }

    public void OnRspQryRULEIntraParameter(CThostFtdcRULEIntraParameterField ruleIntraParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(ruleIntraParameter, rspInfo, requestId, isLast);
    }
}