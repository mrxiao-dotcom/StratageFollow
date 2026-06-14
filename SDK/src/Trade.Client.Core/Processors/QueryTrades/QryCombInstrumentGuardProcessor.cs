using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.QueryTrades;

internal class QryCombInstrumentGuardProcessor(ClientContext context)
    : OnRspQryListResultProcessor<CombInstrumentGuardField>(context, "查询组合合约保护价", VersionType.Multiple)
{
    public void OnRspQryCombInstrumentGuard(CThostFtdcCombInstrumentGuardField combInstrumentGuard, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(combInstrumentGuard, rspInfo, requestId, isLast);
    }

    public int ReqQryCombInstrumentGuard(QryCombInstrumentGuardField qryCombInstrumentGuard)
    {
        qryCombInstrumentGuard.BrokerId = GetBrokerId(qryCombInstrumentGuard.BrokerId);

        return FireQryRequest((api, requestId) => api.ReqQryCombInstrumentGuard(qryCombInstrumentGuard.GetMapField(), requestId));
    }
}