using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.RCAMS;
internal class QryRCAMSInstrParameterProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RCAMSInstrParameterField>(context, "RCAMS合约参数查询")
{
    public int ReqQryRCAMSInstrParameter(QryRCAMSInstrParameterField qryRCAMSInstrParameter)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRCAMSInstrParameter(qryRCAMSInstrParameter.GetMapField(), requestId));
    }

    public void OnRspQryRCAMSInstrParameter(CThostFtdcRCAMSInstrParameterField rcamsInstrParameter, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(rcamsInstrParameter, rspInfo, requestId, isLast);
    }
}