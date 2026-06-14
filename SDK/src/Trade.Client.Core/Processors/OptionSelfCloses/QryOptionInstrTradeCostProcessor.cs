using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.OptionSelfCloses;
internal class QryOptionInstrTradeCostProcessor(ClientContext context)
    : OnRspQryListResultProcessor<OptionInstrTradeCostField>(context, "查询期权交易成本", VersionType.Multiple)
{
    public int ReqQryOptionInstrTradeCost(QryOptionInstrTradeCostField qryOptionInstrTradeCost)
    {
        qryOptionInstrTradeCost.BrokerId = GetBrokerId(qryOptionInstrTradeCost.BrokerId);
        qryOptionInstrTradeCost.InvestorId = GetUserId(qryOptionInstrTradeCost.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryOptionInstrTradeCost(qryOptionInstrTradeCost.GetMapField(), requestId));
    }

    public void OnRspQryOptionInstrTradeCost(CThostFtdcOptionInstrTradeCostField optionInstrTradeCost, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(optionInstrTradeCost, rspInfo, requestId, isLast);
    }
}