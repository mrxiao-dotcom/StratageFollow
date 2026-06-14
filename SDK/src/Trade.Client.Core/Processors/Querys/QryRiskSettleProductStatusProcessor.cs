using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;
internal class QryRiskSettleProductStatusProcessor(ClientContext context)
    : OnRspQryListResultProcessor<RiskSettleProductStatusField>(context, "查询风险结算产品状态")
{
    public int ReqQryRiskSettleProductStatus(QryRiskSettleProductStatusField qryRiskSettleProductStatus)
    {
        return FireQryRequest((api, requestId) => api.ReqQryRiskSettleProductStatus(qryRiskSettleProductStatus.GetMapField(), requestId));
    }

    public void OnRspQryRiskSettleProductStatus(CThostFtdcRiskSettleProductStatusField riskSettleProductStatus, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(riskSettleProductStatus, rspInfo, requestId, isLast);
    }
}
