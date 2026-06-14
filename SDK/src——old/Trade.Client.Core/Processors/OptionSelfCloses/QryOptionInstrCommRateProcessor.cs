using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.OptionSelfCloses;

internal class QryOptionInstrCommRateProcessor(ClientContext context)
    : OnRspQryListResultProcessor<OptionInstrCommRateField>(context, "查询期权合约手续费率", VersionType.Multiple)
{
    public int ReqQryOptionInstrCommRate(QryOptionInstrCommRateField qryOptionInstrCommRate)
    {
        qryOptionInstrCommRate.BrokerId = GetBrokerId(qryOptionInstrCommRate.BrokerId);
        qryOptionInstrCommRate.InvestorId = GetUserId(qryOptionInstrCommRate.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryOptionInstrCommRate(qryOptionInstrCommRate.GetMapField(), requestId));
    }

    public void OnRspQryOptionInstrCommRate(CThostFtdcOptionInstrCommRateField optionInstrCommRate, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(optionInstrCommRate, rspInfo, requestId, isLast);
    }
}