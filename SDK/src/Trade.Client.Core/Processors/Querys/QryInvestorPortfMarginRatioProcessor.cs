using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;
internal class QryInvestorPortfMarginRatioProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorPortfMarginRatioField>(context, "查询投资者组合保证金率")
{
    public int ReqQryInvestorPortfMarginRatio(QryInvestorPortfMarginRatioField qryInvestorPortfMarginRatio)
    {
        return FireQryRequest((api, requestId) => api.ReqQryInvestorPortfMarginRatio(qryInvestorPortfMarginRatio.GetMapField(), requestId));
    }

    public void OnRspQryInvestorPortfMarginRatio(CThostFtdcInvestorPortfMarginRatioField investorPortfMarginRatio, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorPortfMarginRatio, rspInfo, requestId, isLast);
    }
}