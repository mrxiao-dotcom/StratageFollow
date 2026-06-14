using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RULE;
internal class QryRULEInterParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RULEInterParameterField>(context, "RULE跨品种风险折抵参数查询")
{
    public int ReqQryRULEInterParameter(QryRULEInterParameterField qryRULEInterParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRULEInterParameter(qryRULEInterParameter.GetMapField(), requestId));
    }

    public void OnRspQryRULEInterParameter(CThostFtdcRULEInterParameterField ruleInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(ruleInterParameter, rspInfo, requestId, isLast);
    }
}