using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.OptionSelfCloses;
internal class QryOptionSelfCloseProcessor(ClientContext context)
 : OnRspQryListResultProcessor<OptionSelfCloseField>(context, "查询期权自对冲", VersionType.Multiple)
{
    public void OnRspQryOptionSelfClose(CThostFtdcOptionSelfCloseField optionSelfClose, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(optionSelfClose, rspInfo, requestId, isLast);
    }

    public int ReqQryOptionSelfClose(QryOptionSelfCloseField qryOptionSelfClose)
    {
        qryOptionSelfClose.BrokerId = GetBrokerId(qryOptionSelfClose.BrokerId);
        qryOptionSelfClose.InvestorId = GetUserId(qryOptionSelfClose.InvestorId);

        return FireQryRequest((api, requestId) => api.ReqQryOptionSelfClose(qryOptionSelfClose.GetMapField(), requestId));
    }
}