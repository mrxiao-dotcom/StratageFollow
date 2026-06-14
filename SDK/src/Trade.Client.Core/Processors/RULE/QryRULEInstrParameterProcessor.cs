using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RULE;
internal class QryRULEInstrParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RULEInstrParameterField>(context, "RULE合约参数查询")
{
    public int ReqQryRULEInstrParameter(QryRULEInstrParameterField qryRULEInstrParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRULEInstrParameter(qryRULEInstrParameter.GetMapField(), requestId));
    }

    public void OnRspQryRULEInstrParameter(CThostFtdcRULEInstrParameterField ruleInstrParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(ruleInstrParameter, rspInfo, requestId, isLast);
    }
}