using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class QryInstrumentMarginRateProcessor(ClientContext context)
    : OnRspProcessor<InstrumentMarginRateField>(context, "查询合约保证金率", VersionType.Multiple)
{
    public int ReqQryInstrumentMarginRate(QryInstrumentMarginRateField qryInstrumentMarginRate)
    {
        qryInstrumentMarginRate.BrokerId = GetBrokerId(qryInstrumentMarginRate.BrokerId);
        qryInstrumentMarginRate.InvestorId = GetUserId(qryInstrumentMarginRate.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInstrumentMarginRate(qryInstrumentMarginRate.GetMapField(), requestId), qryInstrumentMarginRate.InstrumentId);
    }

    public void OnRspQryInstrumentMarginRate(CThostFtdcInstrumentMarginRateField instrumentMarginRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(instrumentMarginRate, rspInfo, requestId, isLast);
    }
}
