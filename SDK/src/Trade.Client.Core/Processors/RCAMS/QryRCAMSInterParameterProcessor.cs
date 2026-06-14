using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RCAMS;
internal class QryRCAMSInterParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RCAMSInterParameterField>(context, "RCAMS跨品种风险折抵参数查询")
{
    public int ReqQryRCAMSInterParameter(QryRCAMSInterParameterField qryRCAMSInterParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRCAMSInterParameter(qryRCAMSInterParameter.GetMapField(), requestId));
    }

    public void OnRspQryRCAMSInterParameter(CThostFtdcRCAMSInterParameterField rcamsInterParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rcamsInterParameter, rspInfo, requestId, isLast);
    }
}