using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;
internal class QryMMOptionInstrCommRateProcessor(ClientContext context)
    : OnRspQryListResultProcessor<MMOptionInstrCommRateField>(context, "查询做市商期权合约手续费率", VersionType.Multiple)
{
    public int ReqQryMMOptionInstrCommRate(QryMMOptionInstrCommRateField qryMMOptionInstrCommRate)
    {
        qryMMOptionInstrCommRate.BrokerId = GetBrokerId(qryMMOptionInstrCommRate.BrokerId);
        qryMMOptionInstrCommRate.InvestorId = GetUserId(qryMMOptionInstrCommRate.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryMMOptionInstrCommRate(qryMMOptionInstrCommRate.GetMapField(), requestId));
    }

    public void OnRspQryMMOptionInstrCommRate(CThostFtdcMMOptionInstrCommRateField mMOptionInstrCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(mMOptionInstrCommRate, rspInfo, requestId, isLast);
    }
}