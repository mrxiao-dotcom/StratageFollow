using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SettlementInfos;
internal class QrySettlementInfoConfirmProcessor(ClientContext context)
 : OnRspProcessor<SettlementInfoConfirmField>(context, "查询结算信息确认")
{
    public void OnRspQrySettlementInfoConfirm(CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(settlementInfoConfirm, rspInfo, requestId, isLast);
    }

    public int ReqQrySettlementInfoConfirm(QrySettlementInfoConfirmField qrySettlementInfoConfirm)
    {
        qrySettlementInfoConfirm.BrokerId = GetBrokerId(qrySettlementInfoConfirm.BrokerId);
        qrySettlementInfoConfirm.InvestorId = GetUserId(qrySettlementInfoConfirm.InvestorId);
        qrySettlementInfoConfirm.AccountId = GetUserId(qrySettlementInfoConfirm.AccountId);

        return FireQryRequest((api, requestId) => api.ReqQrySettlementInfoConfirm(qrySettlementInfoConfirm.GetMapField(), requestId));
    }
}
