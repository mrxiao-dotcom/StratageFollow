using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;
internal class QryInstrumentProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InstrumentField>(context, "查询合约", VersionType.Multiple)
{
    public int ReqQryInstrument(QryInstrumentField qryInstrument)
    {
        return FireQryRequest((api, requestId) => api.ReqQryInstrument(qryInstrument.GetMapField(), requestId));
    }

    public void OnRspQryInstrument(CThostFtdcInstrumentField instrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(instrument, rspInfo, requestId, isLast);
    }
}