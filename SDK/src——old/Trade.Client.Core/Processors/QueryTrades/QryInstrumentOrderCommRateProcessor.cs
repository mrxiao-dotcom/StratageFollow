using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;

internal class QryInstrumentOrderCommRateProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InstrumentOrderCommRateField>(context, "查询合约报单手续费率", VersionType.Multiple)
{
    public int ReqQryInstrumentOrderCommRate(QryInstrumentOrderCommRateField qryInstrumentOrderCommRate)
    {
        qryInstrumentOrderCommRate.BrokerId = GetBrokerId(qryInstrumentOrderCommRate.BrokerId);
        qryInstrumentOrderCommRate.InvestorId = GetUserId(qryInstrumentOrderCommRate.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInstrumentOrderCommRate(qryInstrumentOrderCommRate.GetMapField(), requestId));
    }

    public void OnRspQryInstrumentOrderCommRate(CThostFtdcInstrumentOrderCommRateField instrumentOrderCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(instrumentOrderCommRate, rspInfo, requestId, isLast);
    }
}