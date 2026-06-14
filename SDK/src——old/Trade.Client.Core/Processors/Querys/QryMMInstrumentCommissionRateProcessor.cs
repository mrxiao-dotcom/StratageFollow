using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;
internal class QryMMInstrumentCommissionRateProcessor(ClientContext context)
    : OnRspQryListResultProcessor<MMInstrumentCommissionRateField>(context, "查询做市商合约手续费率", VersionType.Multiple)
{
    public int ReqQryMMInstrumentCommissionRate(QryMMInstrumentCommissionRateField qryMMInstrumentCommissionRate)
    {
        qryMMInstrumentCommissionRate.BrokerId = GetBrokerId(qryMMInstrumentCommissionRate.BrokerId);
        qryMMInstrumentCommissionRate.InvestorId = GetUserId(qryMMInstrumentCommissionRate.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryMMInstrumentCommissionRate(qryMMInstrumentCommissionRate.GetMapField(), requestId));
    }

    public void OnRspQryMMInstrumentCommissionRate(CThostFtdcMMInstrumentCommissionRateField mmInstrumentCommissionRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(mmInstrumentCommissionRate, rspInfo, requestId, isLast);
    }
}