using Ctp.Sdk.Data.Fields;
using Ctp.Sdk.Data.Structs;
using Trade.Client.Core.Abstracts;

namespace Trade.Client.Core.Processors.Querys;

internal class QryInvestorInfoCommRecProcessor(ClientContext context)
    : OnRspQryListResultProcessor<InvestorInfoCommRecField>(context, "投资者申报费阶梯收取记录查询")
{
    public int ReqQryInvestorInfoCommRec(QryInvestorInfoCommRecField qryInvestorInfoCommRec)
    {
        return FireQryRequest((api, requestId) => api.ReqQryInvestorInfoCommRec(qryInvestorInfoCommRec.GetMapField(), requestId));
    }

    public void OnRspQryInvestorInfoCommRec(CThostFtdcInvestorInfoCommRecField investorInfoCommRec, CThostFtdcRspInfoField rspInfo, int requestId, bool isLast)
    {
        OnRspHandle(investorInfoCommRec, rspInfo, requestId, isLast);
    }
} 