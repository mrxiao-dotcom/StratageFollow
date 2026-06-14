using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SettlementInfos;
internal class SettlementInfoConfirmProcessor(ClientContext context)
 : OnRspProcessor<SettlementInfoConfirmField>(context, "查询结算信息确认")
{
    public void OnRspSettlementInfoConfirm(CThostFtdcSettlementInfoConfirmField settlementInfoConfirm, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(settlementInfoConfirm, rspInfo, requestId, isLast);
    }

    public int ReqSettlementInfoConfirm(SettlementInfoConfirmField pSettlementInfoConfirm)
    {
        pSettlementInfoConfirm.BrokerId = GetBrokerId(pSettlementInfoConfirm.BrokerId);
        pSettlementInfoConfirm.InvestorId = GetUserId(pSettlementInfoConfirm.InvestorId);
        pSettlementInfoConfirm.AccountId = GetUserId(pSettlementInfoConfirm.AccountId);

        return FireRequest((api, requestId) => api.ReqSettlementInfoConfirm(pSettlementInfoConfirm.GetMapField(), requestId));
    }
}
