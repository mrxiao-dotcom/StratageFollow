using Ctp.Sdk.Data;
using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.SettlementInfos;
internal class QrySettlementInfoProcessor(ClientContext context)
 : OnRspQryListResultProcessor<SettlementInfoField>(context, "查询投资者结算结果")
{
    public void OnRspQrySettlementInfo(CThostFtdcSettlementInfoField settlementInfo, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(settlementInfo, rspInfo, requestId, isLast);
    }

    protected override object? OnComplete(List<SettlementInfoField> list)
    {
        var content = list
            .SelectMany(x => x.Content.TrimEnd())
            .ToArray()
            .GetString();

        return content;
    }

    public int ReqQrySettlementInfo(QrySettlementInfoField qrySettlementInfo)
    {
        qrySettlementInfo.BrokerId = GetBrokerId(qrySettlementInfo.BrokerId);
        qrySettlementInfo.InvestorId = GetUserId(qrySettlementInfo.InvestorId);
        qrySettlementInfo.AccountId = GetUserId(qrySettlementInfo.AccountId);

        return FireQryRequest((api, requestId) => api.ReqQrySettlementInfo(qrySettlementInfo.GetMapField(), requestId));
    }
}
