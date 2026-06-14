using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class QryInstrumentCommissionRateProcessor(ClientContext context)
    : OnRspProcessor<InstrumentCommissionRateField>(context, "查询合约手续费率", VersionType.Multiple)
{
    public int ReqQryInstrumentCommissionRate(QryInstrumentCommissionRateField qryInstrumentCommissionRate)
    {
        qryInstrumentCommissionRate.BrokerId = GetBrokerId(qryInstrumentCommissionRate.BrokerId);
        qryInstrumentCommissionRate.InvestorId = GetUserId(qryInstrumentCommissionRate.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryInstrumentCommissionRate(qryInstrumentCommissionRate.GetMapField(), requestId), qryInstrumentCommissionRate.InstrumentId);
    }

    public void OnRspQryInstrumentCommissionRate(CThostFtdcInstrumentCommissionRateField instrumentCommissionRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(instrumentCommissionRate, rspInfo, requestId, isLast);
    }
}
