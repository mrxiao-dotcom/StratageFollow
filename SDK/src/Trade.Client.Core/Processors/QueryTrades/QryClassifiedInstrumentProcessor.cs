using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;

internal class QryClassifiedInstrumentProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InstrumentField>(context, "查询分类合约", VersionType.Multiple)
{
    public int ReqQryClassifiedInstrument(QryClassifiedInstrumentField qryClassifiedInstrument)
    {
        return FireQryRequest((api, requestId) => api.ReqQryClassifiedInstrument(qryClassifiedInstrument.GetMapField(), requestId));
    }

    public void OnRspQryClassifiedInstrument(CThostFtdcInstrumentField instrument, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(instrument, rspInfo, requestId, isLast);
    }
}